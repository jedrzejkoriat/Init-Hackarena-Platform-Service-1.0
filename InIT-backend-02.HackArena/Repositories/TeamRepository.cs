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
        private readonly IMongoCollection<BsonDocument> teamsCollection;
        private readonly IUserRepository userRepository;
        public TeamRepository()
        {
            var mongoDbClient = new MongoDbClient();
            this.teamsCollection = mongoDbClient.GetTeamsCollection();
            this.userRepository = new UserRepository();
        }

        // =============================== CREATE TEAM ==================================

        // Creates team with one user status set as accepted and is_leader set to true
        public async Task CreateTeamAsync(Team newTeam)
        {
            newTeam.Members[0].IsLeader = true;
            newTeam.Members[0].Status = "accepted";

            newTeam.Id = ObjectId.GenerateNewId();

            for (int i = 1; i < newTeam.Members.Count; i++)
            {
                newTeam.Members[i].IsLeader = false;
                newTeam.Members[i].Status = "invited";
                User? user = await userRepository.UserExsistsAsync(newTeam.Members[i].Email);

                if (user != null)
                {
                    newTeam.Members[i].Id = user.Id;
                    await userRepository.AppendInvitationToUser(user, newTeam.Id.Value);
                }

            }

            // Generate a new ObjectId for the team

            await this.teamsCollection.InsertOneAsync(newTeam.ToBsonDocument());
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

        // ============================== PRIVATE METHODS BELOW ==============================

        // Updates a team TODO
        private async Task<bool> UpdateTeamAsync(Team team)
        {
            var bson = team.ToBsonDocument();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            var result = await this.teamsCollection.ReplaceOneAsync(filter, bson);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        // Gets all teams in the collection
        private async Task<List<Team>> GetTeamsAsync()
        {
            var bsonList = await this.teamsCollection.Find(new BsonDocument()).ToListAsync();
            var teams = bsonList.Select(bson => BsonSerializer.Deserialize<Team>(bson)).ToList();
            return teams;
        }

        // Checks if the user is already in the database
        private async Task<bool> ExsistsInDatabase(string email)
        {
            var otherTeams = await GetTeamsAsync();
            bool success = false;

            for (int j = 0; j < otherTeams.Count; j++)
            {
                for (int k = 0; k < otherTeams[j].Members.Count; k++)
                {
                    if (otherTeams[j].Members[k].Email == email)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Gets a team by id
        public async Task<Team> GetTeamAsync(string id)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var bson = await this.teamsCollection.Find(filter).FirstOrDefaultAsync();
            var team = BsonSerializer.Deserialize<Team>(bson);
            return team;
        }
    }
}
