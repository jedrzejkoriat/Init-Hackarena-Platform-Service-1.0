using InIT_backend_02.HackArena.Configuration;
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
        private readonly ILogger<TeamRepository> logger;
        public TeamRepository(IMongoCollection<BsonDocument> teamsCollection, ILogger<TeamRepository> logger)
        {
            this.teamsCollection = teamsCollection;
            this.logger = logger;
        }

        // =============================== CREATE TEAM ==================================
        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail)
        {
            Team newTeam = new Team { Id = ObjectId.GenerateNewId(), Name = createTeamModel.TeamName, Members = new List<Member>(), EventTags = new List<string>() };

            if (createTeamModel.EventTag != null)
            {
                newTeam.EventTags.Add(createTeamModel.EventTag);
            }

            newTeam.Members.Add(CreateNewMember(true, leaderEmail));

            for (int i = 0; i < createTeamModel.Emails.Count; i++)
            {
                newTeam.Members.Add(CreateNewMember(false, createTeamModel.Emails[i]));
            }
            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
        }

        // ============================== CHANGE LEADER ==============================
        public async Task ChangeLeaderAsync(ObjectId teamId, ObjectId newLeaderId)
        {
            Team team = await GetTeamAsync(teamId);

            int? holder = null;
            bool success = false;

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader)
                {
                    holder = i;
                }
                else if (team.Members[i].Id == newLeaderId)
                {
                    if (team.Members[i].Status == Statuses.Invited)
                    {
                        throw new Exception("User is not accepted in the team.");
                    }

                    team.Members[i].IsLeader = true;
                    success = true;
                }
            }

            if (holder != null && success)
            {
                team.Members[holder.Value].IsLeader = false;
            }

            await UpdateTeamAsync(team);
        }

        // =============================== GET ALL TEAMS ==================================
        public async Task<List<Team>> GetUserTeamsAsync(ObjectId userId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.ElemMatch("members", Builders<BsonDocument>.Filter.Eq("_id", userId));
            List<BsonDocument> teams = await this.teamsCollection.Find(filter).ToListAsync();
            
            return teams.Select(bson => BsonSerializer.Deserialize<Team>(bson)).ToList();
        }

        // =============================== GET TEAM ==================================
        public async Task<Team> GetTeamAsync(ObjectId teamId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", teamId);
            BsonDocument bson = await this.teamsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<Team>(bson);
        }

        // ============================== ACCEPT INVITED USER ==============================
        public async Task AcceptUserAsync(ObjectId teamId, ObjectId userId)
        {
            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == userId)
                {
                    team.Members[i].Status = Statuses.Accepted;

                    await UpdateTeamAsync(team);
                    break;
                }
            }
        }

        // ============================== DECLINE/DELETE/LEAVE INVITED USER ==============================
        public async Task RemoveUserAsync(ObjectId teamId, ObjectId userId)
        {
            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == userId)
                {
                    team.Members.RemoveAt(i);

                    if (team.Members.Count == 0)
                    {
                        await DeleteTeamAsync(teamId);
                        return;
                    }

                    await UpdateTeamAsync(team);
                    break;
                }
            }

        }

        // ============================== ADD NEW USER TO TEAM ==============================
        public async Task AddUserAsync(ObjectId teamId, string email)
        {
            Team team = await GetTeamAsync(teamId);
            team.Members.Add(CreateNewMember(false, email));
            await UpdateTeamAsync(team);
        }

        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(ObjectId teamId)
        {
            Team team = await GetTeamAsync(teamId);
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            await this.teamsCollection.DeleteOneAsync(filter);
        }

        // ============================== CHECK IF USER IS TEAM LEADER ==============================
        public async Task<bool> IsLeaderAsync(ObjectId teamId, ObjectId requesterId)
        {
            Team team = await GetTeamAsync(teamId);

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id != requesterId)
                {
                    return false;
                }
            }

            return true;
        }

        // ============================== CHECK IF USER IS IN TEAM ==============================
        public async Task<bool> UserInTeamAsync(ObjectId requesterId)
        {
            List<Team> teams = await GetUserTeamsAsync(requesterId);

            for (int i = 0; i < teams.Count; i++)
            {
                for (int j = 0; j < teams[i].Members.Count; j++)
                {
                    if (teams[i].Members[j].Id == requesterId && teams[i].Members[j].Status == Statuses.Accepted)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // =============================== GET ALL TEAMS OF USER WITH MEMBER COUNT ==================================
        public async Task<List<UserTeamsWithCountModel>> GetUserTeamsWithCountAsync(ObjectId userId)
        {
            List<Team> team = await GetUserTeamsAsync(userId);

            List<UserTeamsWithCountModel> userTeamsWithCount = new List<UserTeamsWithCountModel>();

            for (int i = 0; i < team.Count; i++)
            {
                userTeamsWithCount.Add(new UserTeamsWithCountModel { Id = team[i].Id.ToString(), Name = team[i].Name, MembersCount = team[i].Members.Count });
            }

            return userTeamsWithCount;
        }

        // =============================== GET ALL TEAMS OF USER WITH MEMBER COUNT ==================================
        public async Task AssignTeamToEventAsync(ObjectId teamId, string eventTag)
        {
            Team team = await GetTeamAsync(teamId);
            team.EventTags.Add(eventTag);
            await UpdateTeamAsync(team);
        }

        // =============================== GET ALL TEAMS OF USER WITH MEMBER COUNT ==================================
        public async Task<bool> UserBelongsToTeam(ObjectId teamId, ObjectId userId)
        {
            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == userId)
                {
                    return true;
                }
            }
            return false;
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
                Status = isLeader ? Statuses.Accepted : Statuses.Invited
            };
            return member;
        }
    }
}
