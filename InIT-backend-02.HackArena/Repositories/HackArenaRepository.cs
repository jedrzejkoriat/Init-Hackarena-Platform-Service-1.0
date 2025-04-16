using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class HackArenaRepository : IHackArenaRepository
    {
        private readonly IUserRepository userRepository;
        private readonly ITeamRepository teamRepository;
        public HackArenaRepository(IUserRepository userRepository, ITeamRepository teamRepository)
        {
            this.userRepository = userRepository;
            this.teamRepository = teamRepository;
        }

        // =============================== CREATE TEAM ==================================
        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string leaderEmail)
        {
            (List<ObjectId> memberIds, ObjectId newTeamId) = await teamRepository.CreateTeamEntityAsync(createTeamModel, leaderEmail);

            for (int i = 0; i < memberIds.Count; i++)
            {
                // Append invitations to users - get or create user in the HA25 database and append invitation to the invitations list
                if (i == 0)
                {
                    await userRepository.SetTeamAsCurrentInUserEntityAsync(memberIds[i], newTeamId);
                }
                else
                {
                    await userRepository.AppendTeamInvitationToUserObjectAsync(memberIds[i], newTeamId);
                }
            }
        }

        // =============================== ACCEPT INVITE =================================
        public async Task AcceptInviteAsync(string teamId, string userId)
        {
            ObjectId? previousTeamId = await userRepository.SetTeamAsCurrentInUserEntityAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            if (previousTeamId != null)
            {
                await DeleteUserFromTeamAsync(previousTeamId.Value.ToString(), userId);
            }
            await teamRepository.AcceptOrDeleteInvitedUser(true, ObjectId.Parse(teamId), ObjectId.Parse(userId));
        }

        // =============================== DECLINE INVITE / LEAVE TEAM / DELETE USER ==================================
        public async Task DeleteUserFromTeamAsync(string teamId, string userId)
        {
            await userRepository.DeleteTeamFromUserEntityAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            await teamRepository.AcceptOrDeleteInvitedUser(false, ObjectId.Parse(teamId), ObjectId.Parse(userId));
        }

        // =============================== ADD USER ==================================
        public async Task AddUserAsync(string teamId, string email)
        {
            ObjectId newUserId = await teamRepository.AddNewUserToTeamEntityAsync(ObjectId.Parse(teamId), email);
            await userRepository.AppendTeamInvitationToUserObjectAsync(newUserId, ObjectId.Parse(teamId));
        }

        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(string teamId)
        {
            List<ObjectId> memberIds = await teamRepository.DeleteTeamEntityAsync(ObjectId.Parse(teamId));
            for (int i = 0; i < memberIds.Count; i++)
            {
                await userRepository.DeleteTeamFromUserEntityAsync(memberIds[i], ObjectId.Parse(teamId));
            }
        }

        // ============================== CHANGE LEADER ==============================
        public async Task ChangeLeaderAsync(string teamId, string newLeaderId)
        {
            await teamRepository.ChangeTeamLeaderAsync(ObjectId.Parse(teamId), ObjectId.Parse(newLeaderId));
        }

        // ============================== GET TEAM ==============================
        public async Task<Team> GetTeamAsync(string teamId)
        {
            return await teamRepository.GetTeamAsync(ObjectId.Parse(teamId));
        }

        // =============================== GET ALL TEAMS ==================================
        public async Task<List<Team>> GetTeamsAsync()
        {
            return await teamRepository.GetTeamsAsync();
        }
    }
}
