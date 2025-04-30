using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IMongoDbClientService
    {
        IMongoCollection<BsonDocument> GetTeamsCollection();
        IMongoCollection<BsonDocument> GetEventsCollection();
        IMongoCollection<BsonDocument> GetUsersCollection();
        IMongoCollection<BsonDocument> GetTaskSubmissionsCollection();
        IMongoCollection<BsonDocument> GetTaskAssigmentsCollection();
        IMongoCollection<BsonDocument> GetAdminsCollection();
    }
}
