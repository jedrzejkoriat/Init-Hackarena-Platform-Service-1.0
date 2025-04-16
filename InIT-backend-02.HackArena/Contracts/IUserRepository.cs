using InIT_backend_02.HackArena.Data;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IUserRepository
    {
        Task<bool> UserEntityExsistsAsync(ObjectId userId);
        Task<ObjectId?> SetTeamAsCurrentInUserEntityAsync(ObjectId userId, ObjectId teamId);
        Task DeleteTeamFromUserEntityAsync(ObjectId userId, ObjectId teamId);
        Task<User> GetUserEntityAsync(ObjectId userId);
        Task AppendTeamInvitationToUserObjectAsync(ObjectId userId, ObjectId teamId);
    }
}
