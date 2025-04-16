using System.Threading.Tasks;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IHackArenaRepository
    {
        Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail);
        Task AcceptInviteAsync(string teamId, string userId);
        Task DeleteUserFromTeamAsync(string teamId, string userId);
        Task AddUserAsync(string teamId, string email);
        Task DeleteTeamAsync(string teamId);
        Task ChangeLeaderAsync(string teamId, string newLeaderId);
        Task<Team> GetTeamAsync(string teamId);
        Task<List<Team>> GetTeamsAsync();
    }
}
