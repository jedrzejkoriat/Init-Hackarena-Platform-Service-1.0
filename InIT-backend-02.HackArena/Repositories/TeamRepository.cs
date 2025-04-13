using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly IMongoCollection<BsonDocument> collection;
        private readonly IMongoDatabase database;
        public TeamRepository()
        {
            var mongoDbClient = new MongoDbClient("mongodb+srv://HA25_BACKEND_TEST:test@initdb-tst.j5f7e.mongodb.net/?retryWrites=true&w=majority&appName=InITDB-TST", "HA25-Backend");
            this.database = mongoDbClient.GetDatabase();
            this.collection = this.database.GetCollection<BsonDocument>("Teams");
        }

        public async Task<List<Team>> GetTeamsAsync()
        {
            var bsonList = await this.collection.Find(new BsonDocument()).ToListAsync();
            var teams = bsonList.Select(bson => BsonSerializer.Deserialize<Team>(bson)).ToList();
            return teams;
        }

        public async Task<Team> GetTeamAsync(string id)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var bson = await this.collection.Find(filter).FirstOrDefaultAsync();
            var team = BsonSerializer.Deserialize<Team>(bson);
            return team;
        }

        public async Task CreateTeamAsync(Team team)
        {

            var bson = team.ToBsonDocument();
            await this.collection.InsertOneAsync(bson);
        }

        public async Task<bool> UpdateTeamAsync(Team team)
        {
            var bson = team.ToBsonDocument();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", team.Id);
            var result = await this.collection.ReplaceOneAsync(filter, bson);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteTeamAsync(string id)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var result = await this.collection.DeleteOneAsync(filter);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}
