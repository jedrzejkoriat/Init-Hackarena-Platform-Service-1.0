using System.Threading.Tasks;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IHackArenaService
    {
        Task<Team> GetTeamAsync(ObjectId teamId);
        Task<List<Team>> GetUserTeamsAsync(ObjectId userId);
        Task<List<UserTeamsWithCountModel>> GetUserTeamsWithCountAsync(ObjectId userId);
        Task CreateTeamAsync(CreateTeamModel createTeamModel, string requesterEmail, ObjectId requesterId);
        Task AcceptInviteAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId);
        Task DeclineTeamAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId);
        Task RemoveUserFromTeamAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId);
        Task AddUserAsync(ObjectId teamId, string email, ObjectId requesterId);
        Task ChangeLeaderAsync(ObjectId teamId, ObjectId newLeaderId, ObjectId requesterId);
        Task DeleteTeamAsync(ObjectId teamId, ObjectId requesterId);
        Task AssignTeamToEventAsync(ObjectId teamId, ObjectId eventId, ObjectId requesterId);
        Task<IncomingAndEndedEvents> GetUserIncomingAndEndedEvents(ObjectId userId);
    }
}
