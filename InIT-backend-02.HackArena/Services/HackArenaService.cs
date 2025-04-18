using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Services
{
    public class HackArenaService : IHackArenaService
    {
        private readonly IUserRepository userRepository;
        private readonly ITeamRepository teamRepository;
        private readonly ILogger<HackArenaService> logger;

        public HackArenaService(IUserRepository userRepository, ITeamRepository teamRepository, ILogger<HackArenaService> logger)
        {
            this.userRepository = userRepository;
            this.teamRepository = teamRepository;
            this.logger = logger;
        }

        // =============================== CREATE TEAM ==================================
        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail, ObjectId requesterId)
        {
            if (await UserInTeamAsync(requesterId))
            {
                throw new Exception("User trying to create the team is already in another team.");
            }

            (List<ObjectId> memberIds, ObjectId newTeamId) = await teamRepository.CreateTeamAsync(createTeamModel, leaderEmail);

            for (int i = 0; i < memberIds.Count; i++)
            {
                // Append invitations to users - get or create user in the HA25 database and append invitation to the invitations list
                if (i == 0)
                {
                    await userRepository.SetCurrentTeamAsync(memberIds[i], newTeamId);
                }
                else
                {
                    await userRepository.AppendInvitationAsync(memberIds[i], newTeamId);
                }
            }
        }

        // =============================== ACCEPT INVITE =================================
        public async Task AcceptInviteAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId)
        {
            if (userId != requesterId)
            {
                throw new Exception("Requester ID does not match user ID.");
            }

            ObjectId? previousTeamId = await userRepository.SetCurrentTeamAsync(userId, teamId);
            if (previousTeamId != null)
            {
                await userRepository.RemoveTeamAsync(userId, teamId);
                await teamRepository.RemoveUserAsync(teamId, userId);
            }
            await teamRepository.AcceptUserAsync(teamId, userId);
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

            await userRepository.RemoveTeamAsync(userId, teamId);
            await teamRepository.RemoveUserAsync(teamId, userId);
        }

        // =============================== DELETE USER ==================================
        public async Task RemoveUserFromTeamAsync(ObjectId teamId, ObjectId userId, ObjectId requesterId)
        {
            if (!await IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can remove users from the team.");
            }

            await userRepository.RemoveTeamAsync(userId, teamId);
            await teamRepository.RemoveUserAsync(teamId, userId);
        }

        // =============================== ADD USER ==================================
        public async Task AddUserAsync(ObjectId teamId, string email, ObjectId requesterId)
        {
            if (!await IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can add users to the team.");
            }

            ObjectId newUserId = await teamRepository.AddUserAsync(teamId, email);
            await userRepository.AppendInvitationAsync(newUserId, teamId);
        }

        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(ObjectId teamId, ObjectId requesterId)
        {
            if (!await IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can delete the team.");
            }

            List<ObjectId> memberIds = await teamRepository.DeleteTeamAsync(teamId);
            for (int i = 0; i < memberIds.Count; i++)
            {
                await userRepository.RemoveTeamAsync(memberIds[i], teamId);
            }
        }

        // ============================== CHANGE LEADER ==============================
        public async Task ChangeLeaderAsync(ObjectId teamId, ObjectId newLeaderId, ObjectId requesterId)
        {
            if (!await IsLeaderAsync(teamId, requesterId))
            {
                throw new Exception("Only team leader can delete the team.");
            }

            await teamRepository.ChangeLeaderAsync(teamId, newLeaderId);
        }

        // ============================== GET TEAM ==============================
        public async Task<Team> GetTeamAsync(ObjectId teamId)
        {
            return await teamRepository.GetTeamAsync(teamId);
        }

        // =============================== GET ALL TEAMS ==================================
        public async Task<List<Team>> GetTeamsAsync()
        {
            return await teamRepository.GetTeamsAsync();
        }

        // ============================== PRIVATE METHODS BELOW ==================================


        // =============================== CHECK IF REQUESTER IS LEADER ==================================
        private async Task<bool> IsLeaderAsync(ObjectId teamId, ObjectId requesterId)
        {
            Team team = await teamRepository.GetTeamAsync(teamId);

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id != requesterId)
                {
                    return false;
                }
            }

            return true;
        }

        private async Task<bool> UserInTeamAsync(ObjectId userId)
        {
            if (await userRepository.UserExsistsAsync(userId))
            {
                User user = await userRepository.GetUserAsync(userId);

                if (user.CurrentTeamId == null)
                {
                    return false;
                }

                return true;
            }
            return false;
        }
    }
}
