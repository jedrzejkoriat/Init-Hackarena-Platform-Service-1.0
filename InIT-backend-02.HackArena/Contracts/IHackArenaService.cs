using System.Threading.Tasks;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IHackArenaService
    {
        Task<Team> GetTeamAsync(string teamId);
        Task<List<Team>> GetTeamsAsync();

        Task CreateTeamAsync(CreateTeamModel createTeamModel, string requesterEmail, string requesterId);
        Task AcceptInviteAsync(string teamId, string userId, string requesterId);
        Task DeclineTeamAsync(string teamId, string userId, string requesterId);
        Task RemoveUserFromTeamAsync(string teamId, string userId, string requesterId);
        Task AddUserAsync(string teamId, string email, string requesterId);
        Task ChangeLeaderAsync(string teamId, string newLeaderId, string requesterId);
        Task DeleteTeamAsync(string teamId, string requesterId);
    }
}
