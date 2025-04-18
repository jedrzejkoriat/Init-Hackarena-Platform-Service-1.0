using InIT_backend_02.HackArena.Contracts;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly IMongoCollection<BsonDocument> eventsCollection;
        public EventRepository(IMongoCollection<BsonDocument> eventsCollection)
        {
            this.eventsCollection = eventsCollection;
        }
    }
}
