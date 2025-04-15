using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        public Task<User?> UserExsistsAsync(string email);
        public Task CreateUserAsync(ObjectId teamId, string email);
        public Task<User?> GetUserAsync(string id);
        public Task AppendInvitationToUser(User user, ObjectId teamId);
    }
}
