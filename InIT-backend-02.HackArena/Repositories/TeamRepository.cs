using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly IMongoCollection<BsonDocument> collection;
        private readonly IMongoDatabase database;
        public TeamRepository()
        {
            var mongoDbClient = new MongoDbClient();
            this.database = mongoDbClient.GetDatabase();
            this.collection = this.database.GetCollection<BsonDocument>("Teams");
        }

        // =============================== GET TEAMS ==================================

        // Gets all teams in the collection
        public async Task<List<Team>> GetTeamsAsync()
        {
            var bsonList = await this.collection.Find(new BsonDocument()).ToListAsync();
            var teams = bsonList.Select(bson => BsonSerializer.Deserialize<Team>(bson)).ToList();
            return teams;
        }

        // =============================== GET TEAM ==================================

        // Gets a team by id
        public async Task<Team> GetTeamAsync(string id)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var bson = await this.collection.Find(filter).FirstOrDefaultAsync();
            var team = BsonSerializer.Deserialize<Team>(bson);
            return team;
        }

        // =============================== CREATE TEAM ==================================

        // Creates team with one user status set as accepted and is_leader set to true
        public async Task CreateTeamAsync(Team team)
        {
            team.Members[0].IsLeader = true;
            team.Members[0].Status = "accepted";

            for (int i = 1; i < team.Members.Count; i++)
            {
                // TODO: Check if user is already in team as accepted - then send error/delete from previous team
                team.Members[i].IsLeader = false;
                team.Members[i].Status = "invited";
            }

            team = team with { Id = ObjectId.GenerateNewId() };
            var bson = team.ToBsonDocument();

            await this.collection.InsertOneAsync(bson);
        }

        // =============================== ACCEPT INVITATION ==================================

        // Accepts invitation - updates the user status in team to accepted
        public Task<bool> AcceptInvitationAsync(string id, string userId)
        {
            var team = GetTeamAsync(id);

            // Loops through the members of the team and searches for the user through id
            for (int i = 0; i < team.Result.Members.Count; i++)
            {
                // Updates the user status to accepted if found
                if (team.Result.Members[i].Id == ObjectId.Parse(userId))
                {
                    team.Result.Members[i].Status = "accepted";
                    return UpdateTeamAsync(team.Result);
                }
            }

            // If the user was not found - return false
            return Task.FromResult(false);
        }

        // =============================== DECLINE INVITATION ==================================

        // Decline invitation - deletes the user from the team
        public Task<bool> DeclineInvitationAsync(string id, string userId)
        {
            var team = GetTeamAsync(id);

            // Loops through the members of the team and searches for the user through id
            for (int i = 0; i < team.Result.Members.Count; i++)
            {
                // Deletes the user from team if found
                if (team.Result.Members[i].Id == ObjectId.Parse(userId))
                {
                    team.Result.Members.RemoveAt(i);
                    return UpdateTeamAsync(team.Result);
                }
            }

            // If the user was not found - return false
            return Task.FromResult(false);
        }

        // =============================== ADD USER ==================================

        // Adds user to the team
        public Task<bool> AddUserAsync(string id, string email)
        {
            var team = GetTeamAsync(id);

            // Checks if user can be added to the team
            if (team.Result.Members.Count >= 2)
            {
                return Task.FromResult(false);
            }

            // Checks if user is already in the team
            for (int i = 0; i < team.Result.Members.Count; i++)
            {
                if (team.Result.Members[i].Email == email)
                {
                    return Task.FromResult(false);
                }
            }

            // Adds the user if not found before
            team.Result.Members.Add(new Member
            {
                Email = email,
                IsLeader = false,
                Status = "invited"
            });
            return UpdateTeamAsync(team.Result);

            // If the user was not found - return false
        }



        // ============================== Probably private methods below ==============================

        // Updates a team
        private async Task<bool> UpdateTeamAsync(Team team)
        {
            var bson = team.ToBsonDocument();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            var result = await this.collection.ReplaceOneAsync(filter, bson);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        // Deletes a team by id
        private async Task<bool> DeleteTeamAsync(string id)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var result = await this.collection.DeleteOneAsync(filter);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}
