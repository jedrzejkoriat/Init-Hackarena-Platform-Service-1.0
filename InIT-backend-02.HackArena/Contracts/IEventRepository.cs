using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IEventRepository
    {
        Task<string> GetEventTagAsync(ObjectId eventId);
        Task<EventsByDateModel> GetUserEventsByDateAsync(List<string> eventTags);
    }
}
