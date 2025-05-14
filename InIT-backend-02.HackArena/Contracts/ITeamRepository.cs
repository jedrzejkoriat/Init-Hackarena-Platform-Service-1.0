using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        Task CreateTeamAsync(CreateTeamModel newTeam, string leaderEmail, string token);
        Task ChangeLeaderAsync(ObjectId teamId, ObjectId newLeaderId);
        Task<bool> AcceptUserAsync(ObjectId teamId, ObjectId userId);
        Task RemoveUserAsync(ObjectId teamId, ObjectId userId);
        Task AddUserAsync(ObjectId teamId, string email, string token);
        Task DeleteTeamAsync(ObjectId teamId);
        Task<List<Team>> GetUserTeamsAsync(ObjectId userId);
        Task<List<UserTeamsWithCountModel>> GetUserTeamsWithCountAsync(ObjectId userId);
        Task<Team> GetTeamAsync(ObjectId teamId);
        Task<bool> IsLeaderAsync(ObjectId teamId, ObjectId requesterId);
        Task<bool> UserAcceptedInAnyTeamAsync(ObjectId requesterId);
        Task AssignTeamToEventAsync(ObjectId teamId, string eventTag);
        Task<bool> UserInAnyTeamAsync(ObjectId teamId, ObjectId userId);
        Task CreateTeamSignedOutAsync(CreateTeamModel createTeamModel);
        Task<List<Team>> GetTeamsWithEventTag(string eventTag);
        Task<bool> IsUserInTeamAsync(ObjectId userId, ObjectId teamId);

    }
}
