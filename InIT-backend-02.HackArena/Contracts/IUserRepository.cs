using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        Task<User> GetUserAsync(ObjectId userId);
        Task<bool> UserInTeamAsync(ObjectId userId);
        Task<bool> UserExsistsAsync(ObjectId userId);
        Task<ObjectId?> SetCurrentTeamAsync(ObjectId userId, ObjectId teamId);
        Task RemoveTeamAsync(ObjectId userId, ObjectId teamId);
        Task AppendInvitationAsync(ObjectId userId, ObjectId teamId);
    }
}
