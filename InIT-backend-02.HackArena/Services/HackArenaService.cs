using System.Threading.Tasks;
using AutoMapper;
using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Services
{
    public class HackArenaService : IHackArenaService
    {
        private readonly ITeamRepository teamRepository;
        private readonly IEventRepository eventRepository;
        private readonly IUserRepository userRepository;
        private readonly ILogger<HackArenaService> logger;
        private readonly IMapper mapper;
        private readonly ITaskAssignmentRepository taskAssignmentRepository;
        private readonly ITaskSubmissionRepository taskSubmissionRepository;
        private readonly IAdminRepository adminRepository;

        public HackArenaService(ITeamRepository teamRepository,
            IEventRepository eventRepository,
            IUserRepository userRepository,
            ILogger<HackArenaService> logger,
            IMapper mapper,
            ITaskAssignmentRepository taskAssignmentRepository,
            ITaskSubmissionRepository taskSubmissionRepository,
            IAdminRepository adminRepository)
        {
            this.teamRepository = teamRepository;
            this.eventRepository = eventRepository;
            this.userRepository = userRepository;
            this.logger = logger;
            this.mapper = mapper;
            this.taskAssignmentRepository = taskAssignmentRepository;
            this.taskSubmissionRepository = taskSubmissionRepository;
            this.adminRepository = adminRepository;
        }


        // =============================== UPLOAD FILE TO SERVER ==================================
        public async Task UploadFileAsync(IFormFile file, ObjectId teamId, ObjectId requesterId)
        {
            if (file == null || file.Length == 0)
            {
                throw new Exception("File is empty.");
            }

            var extension = Path.GetExtension(file.FileName);
            if (extension != ".zip")
            {
                throw new Exception("Only .zip files are allowed.");
            }

            // if (!await teamRepository.IsLeaderAsync(teamId, requesterId))
            // {
            //     throw new Exception("Only team leader can upload files.");
            // }

            var projectRoot = AppContext.BaseDirectory;
            var rootPath = Path.GetFullPath(Path.Combine(projectRoot, "../../../.."));
            var targetPath = Path.Combine(rootPath, "Files", "Ha25");
            var fullPath = Path.Combine(targetPath, teamId.ToString() + extension);

            if (!Directory.Exists(targetPath))
            {
                Directory.CreateDirectory(targetPath);
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
        }

        // =============================== GET FILE INFO ==================================
        public async Task<FileInformation> GetFileInfoAsync(ObjectId teamId)
        {
            var projectRoot = AppContext.BaseDirectory;
            var rootPath = Path.GetFullPath(Path.Combine(projectRoot, "../../../.."));
            var targetPath = Path.Combine(rootPath, "Files", "Ha25");
            var fullPath = Path.Combine(targetPath, teamId.ToString() + ".zip");

            if (!File.Exists(fullPath))
            {
                throw new Exception("File not found.");
            }

            var fileInfo = new FileInfo(fullPath);

            var team = await teamRepository.GetTeamAsync(teamId);
            if (team == null)
            {
                throw new Exception("Team not found.");
            }

            var fileInformation = new FileInformation
            {
                DateCreated = fileInfo.CreationTime,
                TeamName = team.Name,
                TeamId = teamId.ToString(),
                FileSize = fileInfo.Length
            };

            return fileInformation;
        }

        // =============================== GET FILE ==================================
        public async Task<IResult> GetFileAsync(ObjectId teamId, ObjectId requesterId)
        {
            if (!await teamRepository.IsUserInTeamAsync(requesterId, teamId) && !await adminRepository.IsAdminAsync(requesterId))
            {
                throw new Exception("User is not in the team.");
            }

            var projectRoot = AppContext.BaseDirectory;
            var rootPath = Path.GetFullPath(Path.Combine(projectRoot, "../../../.."));
            var targetPath = Path.Combine(rootPath, "Files", "Ha25");
            var fullPath = Path.Combine(targetPath, teamId.ToString() + ".zip");

            if (!File.Exists(fullPath))
            {
                throw new Exception("File not found.");
            }

            var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            var contentType = "application/zip";

            return Results.File(fileStream, contentType, Path.GetFileName(fullPath));
        }

        // =============================== GET ALL FILE INFOS ==================================
        public async Task<List<FileInformation>> GetAllFileInfoAsync(ObjectId requesterId)
        {
            if (!await adminRepository.IsAdminAsync(requesterId))
            {
                throw new Exception("Only admin can get all file information.");
            }

            var projectRoot = AppContext.BaseDirectory;
            var rootPath = Path.GetFullPath(Path.Combine(projectRoot, "../../../.."));
            var targetPath = Path.Combine(rootPath, "Files", "Ha25");

            var files = Directory.GetFiles(targetPath);
            logger.LogInformation($"Files found: {targetPath}");

            List<FileInformation> fileInfos = new List<FileInformation>();

            foreach (var filePath in files)
            {
                var fileInfo = new FileInfo(filePath);
                var teamId = Path.GetFileNameWithoutExtension(filePath);

                if (!ObjectId.TryParse(teamId, out ObjectId teamIdObj))
                {
                    throw new Exception("Invalid team ID.");
                }

                var team = await teamRepository.GetTeamAsync(teamIdObj);
                if (team == null)
                {
                    throw new Exception("Team not found.");
                }

                var fileInformation = new FileInformation
                {
                    DateCreated = fileInfo.CreationTime,
                    TeamName = team.Name,
                    TeamId = teamId,
                    FileSize = fileInfo.Length
                };

                fileInfos.Add(fileInformation);
            }

            return fileInfos;
        }

        // =============================== GET ALL USER TEAMS WITH MEMBER COUNT ==================================
        public async Task<List<UserTeamsWithCountModel>> GetUserTeamsWithCountAsync(ObjectId userId)
        {
            return await teamRepository.GetUserTeamsWithCountAsync(userId);
        }

        // =============================== GET USER INCOMING AND ENDED EVENTS ==================================
        public async Task<IncomingAndEndedEvents> GetUserIncomingAndEndedEventsAsync(ObjectId userId)
        {
            List<string> eventTags = await userRepository.GetUserEventTagsAsync(userId);
            return await eventRepository.GetIncomingAndEndedEventsAsync(eventTags);
        }

        // =============================== GET TEAM WITH USER DETAILS ==================================
        public async Task<TeamWithMemberDetailsModel> GetTeamWithMemberDetailsAsync(ObjectId userId, ObjectId teamId, ObjectId requesterId)
        {
            if (userId != requesterId)
            {
                throw new Exception("Requester ID does not match user ID.");
            }

            if (!await teamRepository.UserInAnyTeamAsync(teamId, userId))
            {
                throw new Exception("User does not belong to the team.");
            }

            Team team = await teamRepository.GetTeamAsync(teamId);

            List<User> members = new List<User>();
            for (int i = 0; i < team.Members.Count; i++)
            {
                members.Add(await userRepository.GetUserAsync(team.Members[i].Id));
            }

            List<Event> events = new List<Event>();
            for (int i = 0; i < team.EventTags.Count; i++)
            {
                if (team.EventTags[i].StartsWith("ha"))
                {
                    events.Add(await eventRepository.GetEventByTagAsync(team.EventTags[i]));
                }
            }

            return BuildTeamWithMemberDetailsModel(team, members, events);
        }

        // =============================== CREATE TEAM ==================================
        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail, ObjectId requesterId, string token)
        {
            if (await teamRepository.UserAcceptedInAnyTeamAsync(requesterId))
            {
                throw new Exception("User trying to create the team is already in another team.");
            }

            await teamRepository.CreateTeamAsync(createTeamModel, leaderEmail, token);
        }

        // =============================== CREATE TEAM SIGNED OUT ==================================
        public async Task CreateTeamSignedOutAsync(CreateTeamModel createTeamModel)
        {
            await teamRepository.CreateTeamSignedOutAsync(createTeamModel);
        }

        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(ObjectId teamId, ObjectId requesterId)
        {
            if (!await teamRepository.IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can delete the team.");
            }

            await teamRepository.DeleteTeamAsync(teamId);
        }

        // =============================== ACCEPT INVITE =================================
        public async Task AcceptInviteAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId)
        {
            if (userId != requesterId)
            {
                throw new Exception("Requester ID does not match user ID.");
            }

            if (await teamRepository.UserAcceptedInAnyTeamAsync(userId))
            {
                throw new Exception("User trying to accept is already accepted in another team.");
            }

            if (await teamRepository.AcceptUserAsync(teamId, userId))
            {
                await this.userRepository.AddUserEventTagAsync(userId, "ha_2.5");
            }
        }

        // =============================== DECLINE INVITE / LEAVE TEAM ==================================
        public async Task DeclineTeamAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId)
        {
            if (userId != requesterId)
            {
                throw new Exception("Requester ID does not match user ID.");
            }

            Team team = await teamRepository.GetTeamAsync(teamId);

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id == requesterId && team.Members.Count > 1)
                {
                    throw new Exception("Team leader cannot leave the team if it is not the last user.");
                }
            }

            await teamRepository.RemoveUserAsync(teamId, userId);
        }

        // =============================== REMOVE USER ==================================
        public async Task RemoveUserFromTeamAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId)
        {
            if (!await teamRepository.IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can remove users from the team.");
            }

            await teamRepository.RemoveUserAsync(teamId, userId);
        }

        // =============================== ADD USER ==================================
        public async Task AddUserAsync(ObjectId teamId, string email, ObjectId requesterId, string token)
        {
            if (!await teamRepository.IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can add users to the team.");
            }

            Team team = await teamRepository.GetTeamAsync(teamId);

            if (team.Members.Count >= 3)
            {
                throw new Exception("Team is already full.");
            }

            await teamRepository.AddUserAsync(teamId, email, token);
        }

        // ============================== CHANGE LEADER ==============================
        public async Task ChangeLeaderAsync(ObjectId teamId, ObjectId newLeaderId, ObjectId requesterId)
        {
            if (!await teamRepository.IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only current leader can assign new team leader.");
            }

            await teamRepository.ChangeLeaderAsync(teamId, newLeaderId);
        }

        // =============================== ASSIGNT TEAM FOR EVENT ==================================
        public async Task AssignTeamToEventAsync(ObjectId teamId, ObjectId eventId, ObjectId requesterId)
        {
            if (!await teamRepository.IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can assign team for the event.");
            }

            await teamRepository.AssignTeamToEventAsync(teamId, await eventRepository.GetEventTagAsync(eventId));
        }

        // =============================== ADD TASK CONTENT ==================================
        public async Task AddTaskAssignmentAsync(AddTaskAssignmentModel model, ObjectId adminId)
        {
            if (!await adminRepository.IsAdminAsync(adminId))
            {
                throw new Exception("Only admin can add task assignment.");
            }
            if (model.TaskStartDate == null || model.TaskEndDate == null)
            {
                throw new ArgumentException("Task start date and end date cannot be null.");
            }
            ObjectId taskId = await taskAssignmentRepository.AddTaskAssignmentAsync(model);

            await eventRepository.AddTaskToEventAsync(model.EventTag, taskId, model.TaskStartDate.Value, model.TaskEndDate.Value);
        }

        // =============================== GET TASK ==================================
        public async Task<TaskAssignment> GetTaskAssignmentAsync(ObjectId eventId)
        {
            Event entity = await eventRepository.GetEventAsync(eventId);

            if (entity.TaskData != null)
            {
                if (entity.TaskData.TaskStartDate > DateTime.Now)
                {
                    throw new Exception("Task is not yet available.");
                }
                else if (entity.TaskData.TaskEndDate < DateTime.Now)
                {
                    throw new Exception("Task has already ended.");
                }
                else
                {
                    return await taskAssignmentRepository.GetTaskAssignmentAsync(entity.TaskData.TaskId);
                }
            }
            else
            {
                throw new Exception("Unexpected error occurred.");
            }
        }

        // =============================== ADD TASK SUBMISSION ==================================
        public async Task<TaskModel> AddTaskSubmissionAsync(AddTaskSubmissionModel model, ObjectId teamId, ObjectId taskId, ObjectId requesterId)
        {
            // if (!await teamRepository.IsLeaderAsync(teamId, requesterId))
            // {
            //     throw new Exception("Only team leader can add task submission.");
            // }
            Event eventResult = await eventRepository.GetEventByTaskIdAsync(taskId);
            return await taskSubmissionRepository.AddTaskSubbmissionAsync(model, teamId, taskId, eventResult.EventTag);
        }

        // =============================== GET BEST TASK SUBMISSION ==================================
        public async Task<TaskSubmission?> GetBestTaskSubmissionAsync(ObjectId teamId, ObjectId taskId)
        {
            Event eventResult = await eventRepository.GetEventByTaskIdAsync(taskId);
            bool isHigherBetter = TaskConfig.IsHigherBetter(eventResult.EventTag);
            return await taskSubmissionRepository.GetBestTaskSubmissionAsync(teamId, taskId, isHigherBetter);
        }

        // =============================== GET BEST TASK SUBMISSION OF EACH TEAM ==================================
        public async Task<List<TaskSubmissionModel>> GetBestTaskSubmissionOfEachTeamAsync(ObjectId taskId)
        {
            Event eventResult = await eventRepository.GetEventByTaskIdAsync(taskId);
            bool isHigherBetter = TaskConfig.IsHigherBetter(eventResult.EventTag);

            List<Team> teams = await teamRepository.GetTeamsWithEventTag(eventResult.EventTag);

            List<TaskSubmissionModel> bestTaskSubmissions = new List<TaskSubmissionModel>();

            for (int i = 0; i < teams.Count; i++)
            {
                TaskSubmission? taskSubmission = await taskSubmissionRepository.GetBestTaskSubmissionAsync(teams[i].Id, taskId, isHigherBetter);

                if (taskSubmission != null)
                {
                    TaskSubmissionModel taskSubmissionModel = BuildTaskSubmissionModel(taskSubmission, teams[i]);
                    bestTaskSubmissions.Add(taskSubmissionModel);
                }
            }

            return bestTaskSubmissions;
        }

        // ================================== PRIVATE METHODS BELOW ==================================
        private TeamWithMemberDetailsModel BuildTeamWithMemberDetailsModel(Team team, List<User> members, List<Event> events)
        {
            TeamWithMemberDetailsModel teamWithMemberDetailsModel = new TeamWithMemberDetailsModel
            {
                Id = team.Id.ToString(),
                Name = team.Name,
                Members = new List<MemberWithDetails>(),
                Events = new List<EventsWithDetails>()
            };

            for (int i = 0; i < members.Count; i++)
            {
                MemberWithDetails memberWithDetails = mapper.Map<MemberWithDetails>(members[i]);
                memberWithDetails.Email = members[i].Emails[0];
                memberWithDetails.IsLeader = team.Members[i].IsLeader;
                memberWithDetails.Status = team.Members[i].Status;

                teamWithMemberDetailsModel.Members.Add(memberWithDetails);
            }

            for (int i = 0; i < events.Count; i++)
            {
                EventsWithDetails eventWithDetails = mapper.Map<EventsWithDetails>(events[i]);
                eventWithDetails.Name = new NameDataModel()
                {
                    Text = events[i].Name.Text,
                    Url = events[i].Name.Url
                };
                eventWithDetails.Date = events[i].TimeDate.Start.ToString("dd.MM.yyyy") + "-" + events[i].TimeDate.End.ToString("dd.MM.yyyy");
                teamWithMemberDetailsModel.Events.Add(eventWithDetails);

            }

            return teamWithMemberDetailsModel;
        }
        private TaskSubmissionModel BuildTaskSubmissionModel(TaskSubmission taskSubmission, Team team)
        {
            TaskSubmissionModel taskSubmissionModel = new TaskSubmissionModel
            {
                Id = taskSubmission.Id?.ToString(),
                TeamId = taskSubmission.TeamId?.ToString(),
                TeamName = team.Name,
                TaskId = taskSubmission.TaskId?.ToString(),
                SubmissionDate = taskSubmission.SubmissionDate,
                Answer = taskSubmission.Answer,
                Score = taskSubmission.Score,
                IsValid = taskSubmission.IsValid,
                Message = taskSubmission.Message
            };

            return taskSubmissionModel;
        }
    }
}
