using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        Task<(List<ObjectId> memberIds, ObjectId teamId)> CreateTeamEntityAsync(CreateTeamModel newTeam, string leaderEmail);
        Task ChangeTeamLeaderAsync(ObjectId teamId, ObjectId newLeaderId);
        Task AcceptOrDeleteInvitedUser(bool accepting, ObjectId teamId, ObjectId userId);
        Task<ObjectId> AddNewUserToTeamEntityAsync(ObjectId teamId, string email);
        Task<List<ObjectId>> DeleteTeamEntityAsync(ObjectId teamId);
        Task<List<Team>> GetTeamsAsync();
        Task<Team> GetTeamAsync(ObjectId teamId);
    }
}
