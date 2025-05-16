using AutoMapper;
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
        private readonly IMapper mapper;

        public EventRepository(IMongoDbClientService mongoDbClientService, ILogger<EventRepository> logger, IMapper mapper)
        {
            this.eventsCollection = mongoDbClientService.GetEventsCollection();
            this.logger = logger;
            this.mapper = mapper;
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
            IncomingAndEndedEvents eventsByDateModel = new IncomingAndEndedEvents();

            for (int i = 0; i < eventTags.Count; i++)
            {
                if (eventTags[i].StartsWith("ha_"))
                {
                    try
                    {
                        Event result = await GetEventByTagAsync(eventTags[i]);
                        bool isLive = result.TimeDate.Start < DateTime.Now && result.TimeDate.End > DateTime.Now;
                        bool isTaskActive = result.TaskData != null && result.TaskData.TaskStartDate < DateTime.Now && result.TaskData.TaskEndDate > DateTime.Now;

                        EventsModel model = mapper.Map<EventsModel>(result);
                        model.IsLive = isLive;
                        model.IsTaskActive = isTaskActive;

                        model.taskId = result.TaskData?.TaskId.ToString() ?? null;

                        if (result.TimeDate.End > DateTime.Now)
                        {
                            eventsByDateModel.Incoming.Add(model);
                        }
                        else
                        {
                            eventsByDateModel.Ended.Add(model);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error while getting event by tag: {EventTag}", eventTags[i]);
                        continue;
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

        // ========================= GET ALL EVENTS ==================================
        public async Task<Event> GetEventAsync(ObjectId eventId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", eventId);
            BsonDocument result = await this.eventsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<Event>(result);
        }

        // ========================= ADD TASK TO EVENT ==================================
        public async Task AddTaskToEventAsync(string eventTag, ObjectId taskId, DateTime startDate, DateTime endDate)
        {
            Event entity = await GetEventByTagAsync(eventTag);
            entity.TaskData = new TaskData
            {
                TaskId = taskId,
                TaskStartDate = startDate,
                TaskEndDate = endDate
            };

            await UpdateTeamAsync(entity);
        }

        public async Task<Event> GetEventByTaskIdAsync(ObjectId taskId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("taskData._id", taskId);
            BsonDocument result = await this.eventsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<Event>(result);
        }

        // ========================= UPDATE EVENT ==================================
        private async Task UpdateTeamAsync(Event model)
        {
            BsonDocument bson = model.ToBsonDocument();
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", model.Id);
            await this.eventsCollection.ReplaceOneAsync(filter, bson);
        }
    }
}
