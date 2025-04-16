using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        Task CreateTeamAsync(CreateTeamModel newTeam, string leaderEmail);
        Task AcceptInvitationAsync(string teamId, string userId);
        Task DeleteUserFromTeamAsync(string teamId, string userId);
        Task AddUserToTeamAsync(string teamId, string userId);
        Task DeleteTeamAsync(string teamId);
        Task ChangeTeamLeaderAsync(string teamId, string newLeaderId);
    }
}
