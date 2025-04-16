using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly IMongoCollection<BsonDocument> teamsCollection;
        private readonly IUserRepository userRepository;
        public TeamRepository(IMongoCollection<BsonDocument> teamsCollection, IUserRepository userRepository, ILogger logger)
        {
            this.teamsCollection = teamsCollection;
            this.userRepository = userRepository;
        }
        
        // =============================== GET TEAM ==================================
        private async Task<List<Team>> GetTeamsAsync()
        {
            List<BsonDocument> bsonList = await this.teamsCollection.Find(new BsonDocument()).ToListAsync();
            return bsonList.Select(bson => BsonSerializer.Deserialize<Team>(bson)).ToList();
        }

        // =============================== GET ALL TEAMS ==================================
        public async Task<Team> GetTeamAsync(string id)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            BsonDocument bson = await this.teamsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<Team>(bson);
        }

        // =============================== CREATE TEAM ==================================
        public async Task CreateTeamEntityAsync(CreateTeamModel createTeamModel, string leaderEmail)
        {
            // Create new object of type Team
            Team newTeam = new Team { Id = ObjectId.GenerateNewId(), Name = createTeamModel.TeamName, Members = new List<Member>() };

            // Add new member to the team (leader)
            newTeam.Members.Add(CreateNewMember(true));

            for (int i = 0; i < createTeamModel.Emails.Count; i++)
            {
                // Add new members to the team (members)
                newTeam.Members.Add(CreateNewMember(false));
            }

            for (int i = 0; i < newTeam.Members.Count; i++)
            {
                // Append invitations to users - get or create user in the HA25 database and append invitation to the invitations list
                await userRepository.AppendTeamInvitationToUserObjectAsync(newTeam.Members[i].Id, newTeam.Id);
            }

            // Add team to database
            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
        }

        // =============================== ACCEPT INVITATION ==================================
        public async Task AcceptInvitation(string teamId, string userId)
        {
            ObjectId? previousTeamId = await userRepository.SetTeamAsCurrentInUserEntityAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            if (previousTeamId != null)
            {
                await DeleteUserFromTeamObjectAsync(previousTeamId.Value.ToString(), userId);
            }

            await AcceptOrDeleteInvitedUser(true, teamId, userId);
        }

        // =============================== DELETE USER FROM THE TEAM/DECLINE INVITATION ==================================
        public async Task DeleteUserFromTeamObjectAsync(string teamId, string userId)
        {
            await userRepository.DeleteTeamFromUserEntityAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            await AcceptOrDeleteInvitedUser(false, teamId, userId);
        }

        // =============================== ADD USER ==================================
        public async Task AddUserToTeamAsync(string teamId, string email)
        {
            Team team = await GetTeamAsync(teamId);
            team.Members.Add(CreateNewMember(false));

            await userRepository.AppendTeamInvitationToUserObjectAsync(team.Members[team.Members.Count - 1].Id, ObjectId.Parse(teamId));
            await UpdateTeamAsync(team);
        }

        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(string teamId)
        {
            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                await userRepository.DeleteTeamFromUserEntityAsync(team.Members[i].Id, team.Id);
            }

            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            await this.teamsCollection.DeleteOneAsync(filter);
        }

        // ============================== CHANGE LEADER ==============================
        public async Task ChangeTeamLeaderAsync(string teamId, string newLeaderId)
        {
            Team team = await GetTeamAsync(teamId);

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader)
                {
                    team.Members[i].IsLeader = false;
                }
                else if (team.Members[i].Id == ObjectId.Parse(newLeaderId))
                {
                    team.Members[i].IsLeader = true;
                }
            }

            await UpdateTeamAsync(team);
        }

        // ============================== PRIVATE METHODS BELOW ==============================


        // ============================== UPDATE TEAM ==============================
        private async Task UpdateTeamAsync(Team team)
        {
            BsonDocument bson = team.ToBsonDocument();
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            await this.teamsCollection.ReplaceOneAsync(filter, bson);
        }

        // ============================== CREATE NEW MEMBER ==============================
        private Member CreateNewMember(bool isLeader)
        {
            Member member = new Member
            {
                Id = ObjectId.GenerateNewId(),// TODO: (GetResponseWithObjectId from register service) ObjectId leaderId = await GetUserFromRegisterService(leaderEmail);
                IsLeader = isLeader,
                Status = isLeader ? "accepted" : "invited"
            };
            return member;
        }

        // ============================== ACCEPT OR DELETE INVITED USER ==============================
        private async Task AcceptOrDeleteInvitedUser(bool accepting, string teamId, string userId)
        {

            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == ObjectId.Parse(userId))
                {
                    if (accepting)
                    {
                        team.Members[i].Status = "accepted";
                    }
                    else
                    {
                        team.Members.RemoveAt(i);
                    }

                    await UpdateTeamAsync(team);
                    break;
                }
            }
        }
    }
}
