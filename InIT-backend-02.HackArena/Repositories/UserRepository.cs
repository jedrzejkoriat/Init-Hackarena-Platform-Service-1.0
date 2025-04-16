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

        public async Task<User?> GetUserAsync(string id)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            BsonDocument bson = await this.userCollection.Find(filter).FirstOrDefaultAsync();

            if (bson != null)
            {
                return BsonSerializer.Deserialize<User>(bson);
            }
            return null;
        }

        public async Task<User?> UserExsistsAsync(ObjectId id)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", id);
            BsonDocument bson = await this.userCollection.Find(filter).FirstOrDefaultAsync();

            if (bson != null)
            {
                return BsonSerializer.Deserialize<User>(bson);
            }

            return null;
        }

        public async Task<User> CreateUserAsync(ObjectId userId, ObjectId newTeamId)
        {
            User newUser = new User
            {
                Id = userId,
                CurrentTeamId = null,
                InvitationIds = new List<ObjectId>()
            };

            // Get response with ObjectId from register service
            // TODO: user.Id = GetResponseFromRegister()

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
