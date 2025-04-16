using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        Task CreateTeamEntityAsync(CreateTeamModel newTeam, string leaderEmail);
        Task AddUserToTeamAsync(string teamId, string userId);
        Task AcceptInvitation(string teamId, string userId);
        Task DeleteUserFromTeamObjectAsync(string teamId, string userId);
        Task DeleteTeamAsync(string teamId);
        Task ChangeTeamLeaderAsync(string teamId, string newLeaderId);
    }
}
