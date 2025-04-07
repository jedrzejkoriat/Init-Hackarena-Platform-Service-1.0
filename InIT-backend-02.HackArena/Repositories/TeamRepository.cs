using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly IMongoDatabase database;
        public TeamRepository(string connectionString, string databaseName)
        {
            var mongoDbClient = new MongoDbClient(connectionString, databaseName);
            this.database = mongoDbClient.GetDatabase();
        }

    }
}
