using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        Task<User?> UserExsistsAsync(ObjectId id);
        Task<User> CreateUserAsync(ObjectId userId, ObjectId newTeamId);
        Task<User?> GetUserAsync(string id);
        Task AppendInvitationToUserAsync(ObjectId teamId, User user);
        Task UpdateUserAsync(User user);
    }
}
