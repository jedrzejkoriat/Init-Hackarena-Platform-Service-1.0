using InIT_backend_02.HackArena.Data;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITeamRepository
    {
        public Task CreateTeamAsync(Team team);
        Task AcceptInvitationAsync(string teamId, string userId);
        Task DeclineInvitationAsync(string teamId, string userId);
        Task AddUserToTeamAsync(string teamId, string userId);
        Task DeleteTeamAsync(string teamId);
    }
}
