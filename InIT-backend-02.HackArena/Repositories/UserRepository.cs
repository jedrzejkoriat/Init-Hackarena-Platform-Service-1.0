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
        private readonly ILogger<UserRepository> logger;

        public UserRepository(IMongoCollection<BsonDocument> userCollection, ILogger<UserRepository> logger)
        {
            this.userCollection = userCollection;
            this.logger = logger;
        }

        // Check if user exsists in HA25 database
        public async Task<bool> UserExsistsAsync(ObjectId userId)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("_id", userId);
            return await userCollection.Find(filter).AnyAsync();
        }

        // Get user from HA25 database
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

        // Gets user if exsists or creates new user in the database and appends invitation from team
        public async Task AppendInvitationAsync(ObjectId userId, ObjectId teamId)
        {
            User user;
            if (await UserExsistsAsync(userId))
            {
                user = await GetUserAsync(userId);
            }
            else
            {
                user = await CreateUserAsync(userId);
            }

            user.InvitationIds.Add(teamId);
            await UpdateUserAsync(user);
        }

        // Sets team as current team for user and removes the team from the invitation list
        public async Task<ObjectId?> SetCurrentTeamAsync(ObjectId userId, ObjectId teamId)
        {
            User user;
            if (await UserExsistsAsync(userId))
            {
                user = await GetUserAsync(userId);
            }
            else
            {
                user = await CreateUserAsync(userId);
            }

            ObjectId? previousTeamId = null;

            if (user.CurrentTeamId != null)
            {
                previousTeamId = user.CurrentTeamId;
                user.CurrentTeamId = null;
            }

            for (int i = 0; i < user.InvitationIds.Count; i++)
            {
                if (user.InvitationIds[i] == teamId)
                {
                    user.InvitationIds.RemoveAt(i);
                    break;
                }
            }

            user.CurrentTeamId = teamId;
            await UpdateUserAsync(user);

            return previousTeamId;
        }

        // Removes team from user (from current team or invitation list)
        public async Task RemoveTeamAsync(ObjectId userId, ObjectId teamId)
        {
            User user = await GetUserAsync(userId);
            if (user.CurrentTeamId == teamId)
            {
                user.CurrentTeamId = null;
            }
            else
            {
                for (int i = 0; i < user.InvitationIds.Count; i++)
                {
                    if (user.InvitationIds[i] == teamId)
                    {
                        user.InvitationIds.RemoveAt(i);
                        break;
                    }
                }
            }
            await UpdateUserAsync(user);
        }

        // Updates user in database
        private async Task UpdateUserAsync(User user)
        {
            BsonDocument bson = user.ToBsonDocument();
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", user.Id);
            await this.userCollection.ReplaceOneAsync(filter, bson);
        }

        // Create new user in HA25 database
        private async Task<User> CreateUserAsync(ObjectId userId)
        {
            User newUser = new User
            {
                Id = userId,
                CurrentTeamId = null,
                InvitationIds = new List<ObjectId>()
            };

            await this.userCollection.InsertOneAsync(newUser.ToBsonDocument());

            return newUser;
        }

        public async Task<bool> UserInTeamAsync(ObjectId userId)
        {
            if (await UserExsistsAsync(userId))
            {
                User user = await GetUserAsync(userId);

                if (user.CurrentTeamId == null)
                {
                    return false;
                }

                return true;
            }
            return false;
        }
    }
}
