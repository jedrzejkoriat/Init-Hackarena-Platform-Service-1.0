using InIT_backend_02.HackArena.Data;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        public Task CreateTeamAsync(Team team);
        Task<bool> AcceptInvitationAsync(string id, string userId);
        Task<bool> DeclineInvitationAsync(string id, string userId);
        Task<bool> AddUserAsync(string id, string userId);
        public Task<List<Team>> GetTeamsAsync();
        public Task<Team> GetTeamAsync(string id);
        public Task<bool> UpdateTeamAsync(Team team);
        public Task<bool> DeleteTeamAsync(string id);
    }
}
