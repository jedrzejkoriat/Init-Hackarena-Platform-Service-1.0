using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using InIT_backend_02.HackArena.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System.Runtime.InteropServices.Marshalling;
using InIT_backend_02.HackArena.Models;
using System.Diagnostics.CodeAnalysis;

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

        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail)
        {
            Team newTeam = new Team
            {
                Id = ObjectId.GenerateNewId(),
                Name = createTeamModel.TeamName,
                Members = new List<Member>()
            };

            ObjectId leaderId = ObjectId.GenerateNewId(); // TODO: (GetResponseWithObjectId from register service) ObjectId leaderId = await GetUserFromRegisterService(leaderEmail);

            newTeam.Members.Add(new Member
            {
                Id = leaderId,
                IsLeader = true,
                Status = "accepted"
            });

            for (int i = 0; i < createTeamModel.Emails.Count; i++)
            {
                ObjectId userId = ObjectId.GenerateNewId(); // TODO: (GetResponseWithObjectId from register service) ObjectIduserId = await GetUserFromRegisterService(createTeamModel.Emails[i]);
                newTeam.Members.Add(new Member
                {
                    Id = userId,
                    IsLeader = false,
                    Status = "invited"
                });
            }

            for (int i = 0; i < newTeam.Members.Count; i++)
            {
                if (await userRepository.UserExsistsAsync(newTeam.Members[i].Id))
                {
                    User user = await userRepository.GetUserAsync(newTeam.Members[i].Id);
                    await userRepository.AppendInvitationToUserAsync(newTeam.Id, user);
                }
                else
                {
                    User user = await userRepository.CreateUserAsync(newTeam.Members[i].Id, newTeam.Id);
                    await userRepository.AppendInvitationToUserAsync(newTeam.Id, user);
                }
            }

            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
        }

        // =============================== ACCEPT INVITATION ==================================

        public async Task AcceptInvitationAsync(string teamId, string userId)
        {
            User user = await userRepository.GetUserAsync(ObjectId.Parse(userId));

            // Remove user from previous team
            if (user.CurrentTeamId != null)
            {
                await DeleteUserFromTeamAsync(user.CurrentTeamId.ToString(), userId);
            }

            for (int i = 0; i < user.InvitationIds.Count; i++)
            {
                if (user.InvitationIds[i] == ObjectId.Parse(teamId))
                {
                    // Removes the invitation from the list and adds the accepted team as current team
                    user.InvitationIds.RemoveAt(i);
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
            User user = await userRepository.GetUserAsync(ObjectId.Parse(userId));
            if (user.CurrentTeamId == ObjectId.Parse(teamId))
            {
                user.CurrentTeamId = null;
            }
            else
            {
                for (int i = 0; i < user.InvitationIds.Count; i++)
                {
                    if (user.InvitationIds[i] == ObjectId.Parse(teamId))
                    {
                        user.InvitationIds.RemoveAt(i);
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
            ObjectId userId = ObjectId.GenerateNewId(); // TODO: (GetResponseWithObjectId from register service) ObjectId userId = await GetUserFromRegisterService(email);
            User user;
            
            if (!await userRepository.UserExsistsAsync(userId))
            {
                user = await userRepository.GetUserAsync(userId);
            }
            else
            {
                user = await userRepository.CreateUserAsync(userId, ObjectId.Parse(teamId));
            }

            Team team = await GetTeamAsync(teamId);
            team.Members.Add(new Member
            {
                Id = user.Id,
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
                User? user = await userRepository.GetUserAsync(team.Members[i].Id);
                for (int j = 0; j < user.InvitationIds.Count; j++)
                {
                    if (user.InvitationIds[j] == ObjectId.Parse(teamId))
                    {
                        user.InvitationIds.RemoveAt(j);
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
            bool success = false;

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader)
                {
                    team.Members[i].IsLeader = false;
                    success = true;
                    break;
                }
            }

            if (success)
            {
                for (int i = 0; i < team.Members.Count; i++)
                {
                    if (team.Members[i].Id == ObjectId.Parse(newLeaderId))
                    {
                        team.Members[i].IsLeader = true;
                        await UpdateTeamAsync(team);
                        break;
                    }
                }
            }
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
