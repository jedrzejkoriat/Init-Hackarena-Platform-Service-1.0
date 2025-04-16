using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using InIT_backend_02.HackArena.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Runtime.InteropServices.Marshalling;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly IMongoCollection<BsonDocument> teamsCollection;
        private readonly IUserRepository userRepository;
        private readonly ILogger logger;
        public TeamRepository(IMongoCollection<BsonDocument> teamsCollection, IUserRepository userRepository, ILogger logger)
        {
            this.teamsCollection = teamsCollection;
            this.userRepository = userRepository;
            this.logger = logger;
        }

        // =============================== CREATE TEAM ==================================

        public async Task CreateTeamAsync(Team newTeam)
        {
            newTeam.Id = ObjectId.GenerateNewId();
            for (int i = 0; i < newTeam.Members.Count; i++)
            {
                if (i == 0)
                {
                    // Sets the first user as leader and accepted
                    newTeam.Members[0].IsLeader = true;
                    newTeam.Members[0].Status = "accepted";
                }
                else
                {
                    // Sets other users as not leaders and invited
                    newTeam.Members[i].IsLeader = false;
                    newTeam.Members[i].Status = "invited";
                }

                User? user = await userRepository.UserExsistsAsync(newTeam.Members[i].Email);
                if (user == null)
                {
                    // If user was not found it creates new user
                    user = await userRepository.CreateUserAsync(newTeam.Id.Value, newTeam.Members[i].Email);
                }

                newTeam.Members[i].Id = user.Id;
                await userRepository.AppendInvitationToUserAsync(newTeam.Id.Value, user);
            }

            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
        }

        // =============================== ACCEPT INVITATION ==================================

        public async Task AcceptInvitationAsync(string teamId, string userId)
        {
            User user = await userRepository.GetUserAsync(userId);

            // Remove user from previous team
            if (user.CurrentTeamId != null)
            {
                await DeleteUserFromTeamAsync(user.CurrentTeamId.ToString(), userId);
            }

            for (int i = 0; i < user.Invitations.Count; i++)
            {
                if (user.Invitations[i] == ObjectId.Parse(teamId))
                {
                    // Removes the invitation from the list and adds the accepted team as current team
                    user.Invitations.RemoveAt(i);
                    user.CurrentTeamId = ObjectId.Parse(teamId);
                    await userRepository.UpdateUserAsync(user);
                }
            }

            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == ObjectId.Parse(userId))
                {
                    // Sets the status as accepted in the team entity
                    team.Members[i].Status = "accepted";
                    await UpdateTeamAsync(team);
                }
            }
        }

        // =============================== DELETE USER FROM THE TEAM/DECLINE INVITATION ==================================

        public async Task DeleteUserFromTeamAsync(string teamId, string userId)
        {
            User user = await userRepository.GetUserAsync(userId);
            if (user.CurrentTeamId == ObjectId.Parse(teamId))
            {
                user.CurrentTeamId = null;
            }
            else
            {
                for (int i = 0; i < user.Invitations.Count; i++)
                {
                    if (user.Invitations[i] == ObjectId.Parse(teamId))
                    {
                        user.Invitations.RemoveAt(i);
                    }
                }
            }
            await userRepository.UpdateUserAsync(user);

            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == ObjectId.Parse(userId))
                {
                    team.Members.RemoveAt(i);
                    await UpdateTeamAsync(team);
                    break;
                }
            }
        }

        // =============================== ADD USER ==================================

        // Adds user to the team
        public async Task AddUserToTeamAsync(string teamId, string email)
        {
            User? user = await userRepository.UserExsistsAsync(email);
            if (user == null)
            {
                // If user was not found it creates new user
                user = await userRepository.CreateUserAsync(ObjectId.Parse(teamId), email);
            }

            Team team = await GetTeamAsync(teamId);
            team.Members.Add(new Member
            {
                Id = user.Id,
                Email = user.Email,
                IsLeader = false,
                Status = "invited"
            });

            await UpdateTeamAsync(team);
        }
        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(string teamId)
        {
            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                User? user = await userRepository.GetUserAsync(team.Members[i].Id.ToString());
                for (int j = 0; j < user.Invitations.Count; j++)
                {
                    if (user.Invitations[j] == ObjectId.Parse(teamId))
                    {
                        user.Invitations.RemoveAt(j);
                        await userRepository.UpdateUserAsync(user);
                        break;
                    }
                }
            }

            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            await this.teamsCollection.DeleteOneAsync(filter);
        }

        // ============================== CHANGE LEADER ==============================
        public async Task ChangeTeamLeaderAsync(string teamId, string newLeaderId)
        {
            Team team = await GetTeamAsync(teamId);

            for (int i = 1; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == ObjectId.Parse(newLeaderId))
                {
                    Member holder = team.Members[i];
                    team.Members[i] = team.Members[0];
                    team.Members[0] = holder;

                    team.Members[i].IsLeader = false;
                    team.Members[0].IsLeader = true;
                    break;
                }
            }

            await UpdateTeamAsync(team);
        }

        // ============================== PRIVATE METHODS BELOW ==============================

        // Updates a team
        private async Task UpdateTeamAsync(Team team)
        {
            BsonDocument bson = team.ToBsonDocument();
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            await this.teamsCollection.ReplaceOneAsync(filter, bson);
        }

        // Gets all teams in the collection
        private async Task<List<Team>> GetTeamsAsync()
        {
            List<BsonDocument> bsonList = await this.teamsCollection.Find(new BsonDocument()).ToListAsync();
            return bsonList.Select(bson => BsonSerializer.Deserialize<Team>(bson)).ToList();
        }

        // Gets a team by id
        private async Task<Team> GetTeamAsync(string id)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            BsonDocument bson = await this.teamsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<Team>(bson);
        }
    }
}
