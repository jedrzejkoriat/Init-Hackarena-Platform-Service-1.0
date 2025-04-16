using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        Task<(List<ObjectId> memberIds, ObjectId teamId)> CreateTeamEntityAsync(CreateTeamModel newTeam, string leaderEmail);
        Task ChangeTeamLeaderAsync(string teamId, string newLeaderId);
        Task AcceptOrDeleteInvitedUser(bool accepting, string teamId, string userId);
        Task<ObjectId> AddNewUserToTeamEntityAsync(string teamId, string email);
        Task<List<ObjectId>> DeleteTeamEntityAsync(string teamId);
        Task<List<Team>> GetTeamsAsync();
        Task<Team> GetTeamAsync(string teamId);
    }
}
