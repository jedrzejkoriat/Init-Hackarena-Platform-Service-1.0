using InIT_backend_02.HackArena.Data;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        public Task<List<Team>> GetTeamsAsync();
        public Task<Team> GetTeamAsync(string id);
        public Task CreateTeamAsync(Team team);
        public Task<bool> UpdateTeamAsync(Team team);
        public Task<bool> DeleteTeamAsync(string id);
    }
}
