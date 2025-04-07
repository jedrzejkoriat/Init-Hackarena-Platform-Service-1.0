using System.Text.Json.Serialization;
using System.Threading.Tasks;
using InIT_backend_02.HackArena.Data.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateSlimBuilder(args);


/*            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var mongoDbClient = new MongoDbClient(configuration.GetSection("MongoDB").Get<MongoDbSettings>());
            var database = mongoDbClient.GetDatabase();
            var collection = database.GetCollection<BsonDocument>("Teams");*/

            var app = builder.Build();

            app.Run();
        }
    }
}
