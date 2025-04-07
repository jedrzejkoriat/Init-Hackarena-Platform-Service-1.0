using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Data.Configuration
{
    public class MongoDbClient
    {
        private readonly IMongoDatabase database;

        public MongoDbClient(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            this.database = client.GetDatabase(settings.DatabaseName);
        }

        public IMongoDatabase GetDatabase() => this.database;
    }
}
