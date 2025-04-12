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
        public TeamRepository()
        {
            var mongoDbClient = new MongoDbClient("mongodb+srv://HA25_BACKEND_TEST:test@initdb-tst.j5f7e.mongodb.net/?retryWrites=true&w=majority&appName=InITDB-TST", "HA25-Backend");
			this.collection = mongoDbClient.GetCollection();
		}

        public async Task<List<Team>> GetTeamsAsync()
		{
			var bsonList = await this.collection.Find(new BsonDocument()).ToListAsync();
			var teams = bsonList.Select(bson => BsonSerializer.Deserialize<Team>(bson)).ToList();
            return teams;
		}

        public async Task<Team> GetTeamAsync(string id)
        {
            throw new NotImplementedException();
        }

        public async Task CreateTeamAsync(Team team)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateTeamAsync(Team team)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteTeamAsync(string id)
        {
            throw new NotImplementedException();
        }
    }
}
