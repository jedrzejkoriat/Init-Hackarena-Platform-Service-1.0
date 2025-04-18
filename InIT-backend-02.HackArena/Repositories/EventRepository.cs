using InIT_backend_02.HackArena.Contracts;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly IMongoCollection<BsonDocument> eventsCollection;
        private readonly ILogger<EventRepository> logger;

        public EventRepository(IMongoCollection<BsonDocument> eventsCollection, ILogger<EventRepository> logger)
        {
            this.eventsCollection = eventsCollection;
            this.logger = logger;
        }
    }
}
