using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        public Task<User?> UserExsistsAsync(string email);
        public Task<User> CreateUserAsync(ObjectId teamId, string email);
        public Task<User?> GetUserAsync(string id);
        public Task AppendInvitationToUserAsync(ObjectId teamId, User user);
        public Task UpdateUserAsync(User user);
    }
}
