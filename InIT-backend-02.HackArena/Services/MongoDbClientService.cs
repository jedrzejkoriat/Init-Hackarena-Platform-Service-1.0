using InIT_backend_02.HackArena.Contracts;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Services
{
    public class MongoDbClientService : IMongoDbClientService
    {
        private readonly IMongoDatabase teamsDatabase;
        private readonly IMongoCollection<BsonDocument> teamsCollection;

        private readonly IMongoDatabase eventsDatabase;
        private readonly IMongoCollection<BsonDocument> eventsCollection;

        private readonly IMongoDatabase usersDatabase;
        private readonly IMongoCollection<BsonDocument> usersCollection;

		public MongoDbClientService()
        {
            MongoClient client = new MongoClient(GetConnectionString());
            teamsDatabase = client.GetDatabase("INIT-HackArena");
            teamsCollection = teamsDatabase.GetCollection<BsonDocument>("Teams");

            eventsDatabase = client.GetDatabase("INIT-Events");
            eventsCollection = eventsDatabase.GetCollection<BsonDocument>("Events");

            usersDatabase = client.GetDatabase("INIT-Register");
            usersCollection = usersDatabase.GetCollection<BsonDocument>("Users");
        }

        private string GetConnectionString()
        {
            string mongoDbConnectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            if (mongoDbConnectionString.IsNullOrEmpty())
            {
                throw new Exception("DB_CONNECTION_STRING is not set.");
            }
            return mongoDbConnectionString;
        }

        public IMongoCollection<BsonDocument> GetTeamsCollection() => teamsCollection;
        public IMongoCollection<BsonDocument> GetEventsCollection() => eventsCollection;
        public IMongoCollection<BsonDocument> GetUsersCollection() => usersCollection;
    }
}
