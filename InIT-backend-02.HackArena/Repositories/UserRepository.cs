using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<BsonDocument> usersCollection;
        private readonly ILogger<UserRepository> logger;

        public UserRepository(IMongoDbClientService mongoDbClientService, ILogger<UserRepository> logger)
        {
            this.usersCollection = mongoDbClientService.GetUsersCollection();
            this.logger = logger;
        }

        // =============================== GET USER ==================================
        public async Task<User> GetUserAsync(ObjectId userId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", userId);
            BsonDocument userDocument = await usersCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<User>(userDocument);
        }

        // =============================== GET USER EVENT TAGS ==================================
        public async Task<List<string>> GetUserEventTagsAsync(ObjectId userId)
        {
            return (await GetUserAsync(userId)).EventTags;
        }

        // =============================== ADD EVENT TAG ==================================
        public async Task AddUserEventTagAsync(ObjectId userId, string eventTag)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", userId);
            UpdateDefinition<BsonDocument> update = Builders<BsonDocument>.Update.AddToSet("events", eventTag);
            await usersCollection.UpdateOneAsync(filter, update);
        }
    }
}
