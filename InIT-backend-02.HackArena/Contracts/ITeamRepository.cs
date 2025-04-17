using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        Task<(List<ObjectId> memberIds, ObjectId teamId)> CreateTeamAsync(CreateTeamModel newTeam, string leaderEmail);
        Task ChangeLeaderAsync(ObjectId teamId, ObjectId newLeaderId);
        Task AcceptUserAsync(ObjectId teamId, ObjectId userId);
        Task RemoveUserAsync(ObjectId teamId, ObjectId userId);
        Task<ObjectId> AddUserAsync(ObjectId teamId, string email);
        Task<List<ObjectId>> DeleteTeamAsync(ObjectId teamId);
        Task<List<Team>> GetTeamsAsync();
        Task<Team> GetTeamAsync(ObjectId teamId);
    }
}
