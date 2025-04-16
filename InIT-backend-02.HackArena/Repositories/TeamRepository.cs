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

        // =============================== CREATE TEAM ==================================
        public async Task<(List<ObjectId> memberIds, ObjectId teamId)> CreateTeamEntityAsync(CreateTeamModel createTeamModel, string leaderEmail)
        {
            // Create new object of type Team
            Team newTeam = new Team { Id = ObjectId.GenerateNewId(), Name = createTeamModel.TeamName, Members = new List<Member>() };

            // Add new member to the team (leader)
            newTeam.Members.Add(CreateNewMember(true, leaderEmail));

            for (int i = 0; i < createTeamModel.Emails.Count; i++)
            {
                // Add new members to the team (members)
                newTeam.Members.Add(CreateNewMember(false, createTeamModel.Emails[i]));
            }
            // Add team to database
            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
            return (newTeam.Members.Select(m => m.Id).ToList(), newTeam.Id);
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

        // ============================== ACCEPT OR DELETE INVITED USER ==============================
        public async Task AcceptOrDeleteInvitedUser(bool accepting, string teamId, string userId)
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

        // ============================== ADD NEW USER TO TEAM ==============================
        public async Task<ObjectId> AddNewUserToTeamEntityAsync(string teamId, string email)
        {
            Team team = await GetTeamAsync(teamId);
            team.Members.Add(CreateNewMember(false, email));
            await UpdateTeamAsync(team);
            return team.Members[team.Members.Count - 1].Id;
        }

        // ============================== DELETE TEAM ==============================
        public async Task<List<ObjectId>> DeleteTeamEntityAsync(string teamId)
        {
            Team team = await GetTeamAsync(teamId);
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            await this.teamsCollection.DeleteOneAsync(filter);
            return team.Members.Select(m => m.Id).ToList();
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
        private Member CreateNewMember(bool isLeader, string email)
        {
            Member member = new Member
            {
                Id = ObjectId.GenerateNewId(),// TODO: (GetResponseWithObjectId from register service) ObjectId leaderId = await GetUserFromRegisterService(leaderEmail);
                IsLeader = isLeader,
                Status = isLeader ? "accepted" : "invited"
            };
            return member;
        }
    }
}
