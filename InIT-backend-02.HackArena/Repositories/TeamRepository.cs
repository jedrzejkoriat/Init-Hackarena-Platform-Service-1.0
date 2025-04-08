using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly IMongoDatabase context;
        public TeamRepository(string connectionString, string databaseName)
        {
            var mongoDbClient = new MongoDbClient(connectionString, databaseName);
            this.context = mongoDbClient.GetDatabase();
        }

        public async Task<List<Team>> GetTeamsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Team> GetTeamAsync(string id)
        {
            throw new NotImplementedException();
        }

        public async Task CreateTeamAsync(Team team)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateTeamAsync(Team team)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteTeamAsync(string id)
        {
            throw new NotImplementedException();
        }
    }
}
