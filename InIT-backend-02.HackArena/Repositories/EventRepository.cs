using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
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

        public async Task<string> GetEventTagAsync(ObjectId eventId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", eventId);
            BsonDocument result = await this.eventsCollection.Find(filter).FirstOrDefaultAsync();
            Event entity = BsonSerializer.Deserialize<Event>(result);

            return entity.EventTag;
        }

        public async Task<EventsByDateModel> GetUserEventsByDateAsync(List<string> eventTags)
        {

            return new EventsByDateModel();
        }

    }
}
