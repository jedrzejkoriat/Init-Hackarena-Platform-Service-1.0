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

        // ========================= GET EVENT TAG ==================================
        public async Task<string> GetEventTagAsync(ObjectId eventId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", eventId);
            BsonDocument result = await this.eventsCollection.Find(filter).FirstOrDefaultAsync();
            Event entity = BsonSerializer.Deserialize<Event>(result);

            return entity.EventTag;
        }

        // ========================= GET INCOMING AND ENDED EVENTS ASSIGNED TO USER ==================================
        public async Task<IncomingAndEndedEvents> GetIncomingAndEndedEventsAsync(List<string> eventTags)
        {
            IncomingAndEndedEvents eventsByDateModel = new IncomingAndEndedEvents ();

            for (int i = 0; i < eventTags.Count; i++)
            {
                if (eventTags[i].StartsWith("ha"))
                {
                    Event result = await GetEventByTagAsync(eventTags[i]);

                    if (result.TimeDate.End > DateTime.UtcNow)
                    {
                        eventsByDateModel.Incoming.Add(new EventsModel
                        {
                            Id = result.Id.ToString(),
                            Name = new NameDataModel
                            {
                                Text = result.Name.Text,
                                Url = result.Name.Url
                            },
                            Thumbnail = result.Thumbnail
                        });
                    }
                    else
                    {
                        eventsByDateModel.Ended.Add(new EventsModel
                        {
                            Id = result.Id.ToString(),
                            Name = new NameDataModel
                            {
                                Text = result.Name.Text,
                                Url = result.Name.Url
                            },
                            Thumbnail = result.Thumbnail
                        });
                    }

                }
            }

            return eventsByDateModel;
        }

        // ========================= GET EVENT BY TAG ==================================
        public async Task<Event> GetEventByTagAsync(string eventTag)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("eventTag", eventTag);
            BsonDocument result = await this.eventsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<Event>(result);
        }

    }
}
