using InIT_backend_02.HackArena.Contracts;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Services
{
    public class MongoDbClientService : IMongoDbClientService
    {
        private readonly IMongoDatabase hackarenaDatabase;
        private readonly IMongoCollection<BsonDocument> teamsCollection;

        private readonly IMongoDatabase eventsDatabase;
        private readonly IMongoCollection<BsonDocument> eventsCollection;
        private readonly IMongoCollection<BsonDocument> tasksCollection;
        private readonly IMongoCollection<BsonDocument> taskSubmissionsCollection;
        private readonly IMongoCollection<BsonDocument> adminsCollection;

        private readonly IMongoDatabase registerDatabase;
        private readonly IMongoCollection<BsonDocument> usersCollection;


		public MongoDbClientService()
        {
            MongoClient client = new MongoClient(GetConnectionString());
            this.hackarenaDatabase = client.GetDatabase("INIT-HackArena");
            this.teamsCollection = this.hackarenaDatabase.GetCollection<BsonDocument>("Teams");

            this.eventsDatabase = client.GetDatabase("INIT-Events");
            this.eventsCollection = this.eventsDatabase.GetCollection<BsonDocument>("Events");
            this.tasksCollection = this.eventsDatabase.GetCollection<BsonDocument>("Tasks");
            this.taskSubmissionsCollection = this.eventsDatabase.GetCollection<BsonDocument>("TaskSubmissions");

            this.registerDatabase = client.GetDatabase("INIT-Register");
            this.usersCollection = this.registerDatabase.GetCollection<BsonDocument>("Users");
            this.adminsCollection = this.registerDatabase.GetCollection<BsonDocument>("Admins");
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

        public IMongoCollection<BsonDocument> GetTeamsCollection() => this.teamsCollection;
        public IMongoCollection<BsonDocument> GetEventsCollection() => this.eventsCollection;
        public IMongoCollection<BsonDocument> GetUsersCollection() => this.usersCollection;
        public IMongoCollection<BsonDocument> GetTaskAssigmentsCollection() => this.tasksCollection;
        public IMongoCollection<BsonDocument> GetTaskSubmissionsCollection() => this.taskSubmissionsCollection;
        public IMongoCollection<BsonDocument> GetAdminsCollection() => this.adminsCollection;
    }
}
