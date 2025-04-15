using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        Task<User?> UserExsistsAsync(string email);
        Task<User> CreateUserAsync(ObjectId teamId, string email);
        Task<User?> GetUserAsync(string id);
        Task AppendInvitationToUserAsync(ObjectId teamId, User user);
        Task UpdateUserAsync(User user);
    }
}
