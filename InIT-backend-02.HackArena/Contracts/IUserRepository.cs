using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        Task<bool> UserExsistsAsync(ObjectId userId);
        Task<bool> SetTeamAsCurrentAsync(ObjectId userId, ObjectId teamId);
        Task RemoveTeamFromUserAsync(ObjectId userId, ObjectId teamId);
        Task<User> GetUserAsync(ObjectId userId);
        Task AppendInvitationToUserAsync(ObjectId userId, ObjectId teamId);
        Task UpdateUserAsync(User user);
    }
}
