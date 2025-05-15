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
        private readonly IRegisterApiService registerApiService;

        public TeamRepository(IMongoDbClientService mongoDbClientService, ILogger<TeamRepository> logger, IRegisterApiService registerApiService)
        {
            this.teamsCollection = mongoDbClientService.GetTeamsCollection();
            this.logger = logger;
            this.registerApiService = registerApiService;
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

        public async Task<bool> IsUserInTeamAsync(ObjectId userId, ObjectId teamId)
        {
            Team team = await GetTeamAsync(teamId);
            return team.Members.Any(u => u.Id == userId);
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

        // =============================== CREATE TEAM ==================================
        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail, string token)
        {
            Team newTeam = new Team { Id = ObjectId.GenerateNewId(), Name = createTeamModel.TeamName, Members = new List<Member>(), EventTags = new List<string>() };

            if (createTeamModel.EventTag != null)
            {
                newTeam.EventTags.Add(createTeamModel.EventTag);
            }

            Member leader = await CreateNewMember(true, leaderEmail, newTeam.Id, createTeamModel.TeamName, true);
            newTeam.Members.Add(leader);

            var usersWithoutLeader = createTeamModel.Emails.Where(email => email != leaderEmail).ToList();

            for (int i = 0; i < usersWithoutLeader.Count(); i++)
            {
                Member newMember = await CreateNewMember(false, usersWithoutLeader[i], newTeam.Id, createTeamModel.TeamName);

                if (newTeam.Members.Any(m => m.Id == newMember.Id))
                {
                    continue;
                }
                else
                {
                    newTeam.Members.Add(newMember);
                }
            }

            if (newTeam.Members.Count > 3)
            {
                throw new Exception("Team size has been exceeded.");
            }

            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
        }

        // =============================== CREATE TEAM SIGNED OUT ==================================
        public async Task CreateTeamSignedOutAsync(CreateTeamModel createTeamModel)
        {
            Team newTeam = new Team { Id = ObjectId.GenerateNewId(), Name = createTeamModel.TeamName, Members = new List<Member>(), EventTags = new List<string>() };

            if (createTeamModel.EventTag != null)
            {
                newTeam.EventTags.Add(createTeamModel.EventTag);
            }

            for (int i = 0; i < createTeamModel.Emails.Count; i++)
            {
                Member newMember;
                if (i == 0)
                {
                    newMember = await CreateNewMember(true, createTeamModel.Emails[i], newTeam.Id, createTeamModel.TeamName);
                    if (await UserAcceptedInAnyTeamAsync(newMember.Id))
                    {
                        throw new Exception("User trying to create the team is already in another team.");
                    }
                }
                else
                {
                    newMember = await CreateNewMember(false, createTeamModel.Emails[i], newTeam.Id, createTeamModel.TeamName);
                }

                if (newTeam.Members.Any(m => m.Id == newMember.Id))
                {
                    continue;
                }
                else
                {
                    newTeam.Members.Add(newMember);
                }
            }

            if (newTeam.Members.Count > 3)
            {
                throw new Exception("Team size has been exceeded.");
            }

            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
        }

        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(ObjectId teamId)
        {
            Team team = await GetTeamAsync(teamId);
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            await this.teamsCollection.DeleteOneAsync(filter);
        }

        // ============================== ACCEPT INVITED USER ==============================
        public async Task<bool> AcceptUserAsync(ObjectId teamId, ObjectId userId)
        {
            bool success = false;
            Team team = await GetTeamAsync(teamId);
            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].Id == userId)
                {
                    team.Members[i].Status = Statuses.Accepted;
                    success = true;
                    break;
                }
            }
            await UpdateTeamAsync(team);
            return success;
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
        public async Task AddUserAsync(ObjectId teamId, string email, string token)
        {
            Team team = await GetTeamAsync(teamId);

            Member newMember = await CreateNewMember(false, email, team.Id, team.Name);
            if (team.Members.Any(m => m.Id == newMember.Id))
            {
                throw new Exception("This user is already added to team");
            }
            else
            {
                team.Members.Add(newMember);
            }

            if (team.Members.Count > 3)
            {
                throw new Exception("Team size has been exceeded.");
            }
            await UpdateTeamAsync(team);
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

        // =============================== ASSIGNT TEAM TO EVENT ==================================
        public async Task AssignTeamToEventAsync(ObjectId teamId, string eventTag)
        {
            Team team = await GetTeamAsync(teamId);
            team.EventTags.Add(eventTag);
            await UpdateTeamAsync(team);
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

        // ============================== CHECK IF USER IS ACCEPTED IN ANY TEAM ==============================
        public async Task<bool> UserAcceptedInAnyTeamAsync(ObjectId requesterId)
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

        // =============================== CHECK IF USER IS IN ANY TEAM ==================================
        public async Task<bool> UserInAnyTeamAsync(ObjectId teamId, ObjectId userId)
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

        public async Task<List<Team>> GetTeamsWithEventTag(string eventTag)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.AnyEq("events", eventTag);
            List<BsonDocument> documents = await this.teamsCollection.Find(filter).ToListAsync();
            return documents.Select(doc => BsonSerializer.Deserialize<Team>(doc)).ToList();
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
        private async Task<Member> CreateNewMember(bool isLeader, string email, ObjectId teamId, string teamName, bool isAccepted = false)
        {
            ObjectId? userId = await this.registerApiService.CreateNewUserAsync(email, teamId, teamName, isLeader && isAccepted);

            Member member = new Member
            {
                Id = userId.Value,
                IsLeader = isLeader,
                Status = isAccepted ? Statuses.Accepted : Statuses.Invited
            };
            return member;
        }
    }
}
