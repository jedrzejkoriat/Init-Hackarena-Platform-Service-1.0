using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Data.Configuration
{
    public class MongoDbClient
    {
        private readonly IMongoDatabase database;

        public MongoDbClient(string connectionString, string databaseName)
        {
            var client = new MongoClient(connectionString);
            this.database = client.GetDatabase(databaseName);
        }

        public IMongoDatabase GetDatabase() => this.database;
    }
}
