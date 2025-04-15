using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Data.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<BsonDocument> userCollection;

        public UserRepository()
        {
            var mongoDbClient = new MongoDbClient();
            this.userCollection = mongoDbClient.GetUsersCollection();
        }

        public async Task<User?> GetUserAsync(string id)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var bson = await this.userCollection.Find(filter).FirstOrDefaultAsync();

            if (bson != null)
            {
                return BsonSerializer.Deserialize<User>(bson);
            }
            return null;
        }

        public async Task<User?> UserExsistsAsync(string email)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("email", email);
            var bson = await this.userCollection.Find(filter).FirstOrDefaultAsync();

            if (bson != null)
            {
                return BsonSerializer.Deserialize<User>(bson);
            }
            return null;
        }

        public async Task CreateUserAsync(ObjectId teamId, string email)
        {
            User newUser = new User
            {
                Email = email,
                Invitations = new List<ObjectId> { teamId }
            };

            // Get response with ObjectId from register service
            // user.Id = GetResponseFromRegister()

            await this.userCollection.InsertOneAsync(newUser.ToBsonDocument());
        }

        public async Task AppendInvitationToUser(User user, ObjectId teamId)
        {
            user.Invitations.Add(teamId);

            var bson = user.ToBsonDocument();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", user.Id);
            await this.userCollection.ReplaceOneAsync(filter, bson);
        }
    }
}
