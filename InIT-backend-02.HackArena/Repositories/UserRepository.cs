using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using InIT_backend_02.HackArena.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<BsonDocument> userCollection;
        private readonly ILogger logger;

        public UserRepository(IMongoCollection<BsonDocument> userCollection, ILogger logger)
        {
            this.userCollection = userCollection;
            this.logger = logger;
        }

        public async Task<bool> UserExsistsAsync(ObjectId userId)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", userId);
            return await userCollection.Find(filter).AnyAsync();
        }

        public async Task<User> GetUserAsync(ObjectId userId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", userId);
            BsonDocument bson = await this.userCollection.Find(filter).FirstOrDefaultAsync();

            if (bson != null)
            {
                return BsonSerializer.Deserialize<User>(bson);
            }
            return null;
        }

        public async Task<User> CreateUserAsync(ObjectId userId, ObjectId teamId)
        {
            User newUser = new User
            {
                Id = userId,
                CurrentTeamId = null,
                InvitationIds = new List<ObjectId> { teamId }
            };

            await this.userCollection.InsertOneAsync(newUser.ToBsonDocument());

            return newUser;
        }

        public async Task AppendInvitationToUserAsync(ObjectId teamId, User user)
        {
            user.InvitationIds.Add(teamId);
            await UpdateUserAsync(user);
        }

        public async Task UpdateUserAsync(User user)
        {
            BsonDocument bson = user.ToBsonDocument();
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", user.Id);
            await this.userCollection.ReplaceOneAsync(filter, bson);
        }
    }
}
