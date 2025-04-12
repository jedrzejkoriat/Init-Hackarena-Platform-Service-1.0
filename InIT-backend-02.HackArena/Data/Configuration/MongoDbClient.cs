using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Data.Configuration
{
    public class MongoDbClient
    {
        private readonly IMongoDatabase database;
        private readonly IMongoCollection<BsonDocument> collection;

		public MongoDbClient(string connectionString, string databaseName)
        {
            var client = new MongoClient(connectionString);
            this.database = client.GetDatabase(databaseName);
            this.collection = this.database.GetCollection<BsonDocument>("Teams");
		}

        public IMongoDatabase GetDatabase() => this.database;
        public IMongoCollection<BsonDocument> GetCollection() => this.collection;
	}
}
