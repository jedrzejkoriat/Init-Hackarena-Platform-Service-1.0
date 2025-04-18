using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Data.Configuration
{
    public class MongoDbClient
    {
        private readonly IMongoDatabase teamsDatabase;
        private readonly IMongoCollection<BsonDocument> teamsCollection;

        private readonly IMongoDatabase eventsDatabase;
        private readonly IMongoCollection<BsonDocument> eventsCollection;

        private readonly IMongoDatabase usersDatabase;
        private readonly IMongoCollection<BsonDocument> usersCollection;

		public MongoDbClient()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true)
                .Build();

            string connectionString = configuration.GetConnectionString("DefaultConnection");

            MongoClient client = new MongoClient(connectionString);
            this.teamsDatabase = client.GetDatabase("INIT-HackArena");
            this.teamsCollection = this.teamsDatabase.GetCollection<BsonDocument>("Teams");

            this.eventsDatabase = client.GetDatabase("INIT-Events");
            this.eventsCollection = this.eventsDatabase.GetCollection<BsonDocument>("Events");

            this.usersDatabase = client.GetDatabase("INIT-Register");
            this.usersCollection = this.usersDatabase.GetCollection<BsonDocument>("Users");
        }

        public IMongoCollection<BsonDocument> GetTeamsCollection() => this.teamsCollection;
        public IMongoCollection<BsonDocument> GetEventsCollection() => this.eventsCollection;
        public IMongoCollection<BsonDocument> GetUsersCollection() => this.usersCollection;
    }
}
