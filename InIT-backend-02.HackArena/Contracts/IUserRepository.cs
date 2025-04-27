using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        Task<User> GetUserAsync(ObjectId userId);
        Task<List<string>> GetUserEventTagsAsync(ObjectId userId);
        Task AddUserEventTagAsync(ObjectId userId, string eventTag);
    }
}
