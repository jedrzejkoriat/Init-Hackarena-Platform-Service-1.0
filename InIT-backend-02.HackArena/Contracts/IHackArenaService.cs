using System.Threading.Tasks;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IHackArenaService
    {
        Task<List<UserTeamsWithCountModel>> GetUserTeamsWithCountAsync(ObjectId userId);
        Task CreateTeamAsync(CreateTeamModel createTeamModel, string requesterEmail, ObjectId requesterId, string token);
        Task AcceptInviteAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId);
        Task DeclineTeamAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId);
        Task RemoveUserFromTeamAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId);
        Task AddUserAsync(ObjectId teamId, string email, ObjectId requesterId, string token);
        Task ChangeLeaderAsync(ObjectId teamId, ObjectId newLeaderId, ObjectId requesterId);
        Task DeleteTeamAsync(ObjectId teamId, ObjectId requesterId);
        Task AssignTeamToEventAsync(ObjectId teamId, ObjectId eventId, ObjectId requesterId);
        Task<IncomingAndEndedEvents> GetUserIncomingAndEndedEventsAsync(ObjectId userId);
        Task<TeamWithMemberDetailsModel> GetTeamWithMemberDetailsAsync(ObjectId userId, ObjectId teamId, ObjectId requesterId);
        Task CreateTeamSignedOutAsync(CreateTeamModel createTeamModel);
        Task AddTaskAssignmentAsync(AddTaskAssignmentModel model, ObjectId userId);
        Task<TaskAssignment> GetTaskAssignmentAsync(ObjectId eventId);
        Task<TaskModel> AddTaskSubmissionAsync(AddTaskSubmissionModel model, ObjectId teamId, ObjectId taskId, ObjectId requesterId);
        Task<TaskSubmission?> GetBestTaskSubmissionAsync(ObjectId teamId, ObjectId taskId);
        Task<List<TaskSubmissionModel>> GetBestTaskSubmissionOfEachTeamAsync(ObjectId taskId);
        Task UploadFileAsync(IFormFile file, ObjectId teamId, ObjectId requesterId);
        Task<FileInformation> GetFileInfoAsync(ObjectId teamId);
        Task<IResult> GetFileAsync(ObjectId teamId, ObjectId requesterId);
        Task<List<FileInformation>> GetAllFileInfoAsync(ObjectId requesterId);

    }
}
