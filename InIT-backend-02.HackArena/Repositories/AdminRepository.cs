using System.Runtime.CompilerServices;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly IMongoCollection<BsonDocument> adminsCollection;
        public AdminRepository(IMongoDbClientService mongoDbClientService)
        {
            this.adminsCollection = mongoDbClientService.GetAdminsCollection();
        }

        public async Task<bool> IsAdminAsync(ObjectId adminId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", adminId);
            return await this.adminsCollection.Find(filter).AnyAsync();
        }
    }
}
