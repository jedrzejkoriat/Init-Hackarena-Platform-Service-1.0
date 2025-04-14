using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Data.Configuration
{
    public class MongoDbClient
    {
        private readonly IMongoDatabase database;
        private readonly IMongoCollection<BsonDocument> collection;

		public MongoDbClient()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // zapewnia, że znajdziesz plik w aktualnym katalogu
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true) // dla dev/produkcji
                .Build();

            string connectionString = configuration.GetConnectionString("DefaultConnection");

            var client = new MongoClient(connectionString);
            this.database = client.GetDatabase("HA25-Backend");
            this.collection = this.database.GetCollection<BsonDocument>("Teams");
		}

        public IMongoDatabase GetDatabase() => this.database;
        public IMongoCollection<BsonDocument> GetCollection() => this.collection;
	}
}
