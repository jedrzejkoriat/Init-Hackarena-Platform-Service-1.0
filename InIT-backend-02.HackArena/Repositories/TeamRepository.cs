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
using System.Net.NetworkInformation;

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

        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail)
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
                // Append invitations to users
                await userRepository.AppendInvitationToUserAsync(newTeam.Members[i].Id, newTeam.Id);
            }

            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
        }

        // =============================== ACCEPT INVITATION ==================================

        public async Task AcceptInvitationAsync(string teamId, string userId)
        {
            if (await userRepository.SetTeamAsCurrentAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId)))
            {
                await DeleteUserFromTeamAsync(teamId, userId);
            }

            await AcceptOrDeleteInvitedUser(true, teamId, userId);
        }

        // =============================== DELETE USER FROM THE TEAM/DECLINE INVITATION ==================================

        public async Task DeleteUserFromTeamAsync(string teamId, string userId)
        {
            await userRepository.RemoveTeamFromUserAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            await AcceptOrDeleteInvitedUser(false, teamId, userId);
        }

        // =============================== ADD USER ==================================

        // Adds user to the team
        public async Task AddUserToTeamAsync(string teamId, string email)
        {
            Team team = await GetTeamAsync(teamId);
            team.Members.Add(CreateNewMember(false));

            await userRepository.AppendInvitationToUserAsync(team.Members[team.Members.Count - 1].Id, ObjectId.Parse(teamId));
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
