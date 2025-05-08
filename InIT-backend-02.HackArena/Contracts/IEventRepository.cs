using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IEventRepository
    {
        Task<string> GetEventTagAsync(ObjectId eventId);
        Task<Event> GetEventByTagAsync(string eventTag);
        Task<IncomingAndEndedEvents> GetIncomingAndEndedEventsAsync(List<string> eventTags);
        Task AddTaskToEventAsync(string eventTag, ObjectId taskId, DateTime startDate, DateTime endDate);
        Task<Event> GetEventAsync(ObjectId eventId);
        Task<Event> GetEventByTaskIdAsync(ObjectId taskId);
    }
}
