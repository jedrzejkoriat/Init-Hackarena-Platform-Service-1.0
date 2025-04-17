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
        public HackArenaService(IUserRepository userRepository, ITeamRepository teamRepository)
        {
            this.userRepository = userRepository;
            this.teamRepository = teamRepository;
        }

        // =============================== CREATE TEAM ==================================
        public async Task CreateTeamAsync(CreateTeamModel createTeamModel, string requesterEmail, string requesterId)
        {
            if (await userRepository.UserInTeamAsync(ObjectId.Parse(requesterId)))
            {
                throw new Exception("User trying to create the team is already in another team.");
            }

            (List<ObjectId> memberIds, ObjectId newTeamId) = await teamRepository.CreateTeamAsync(createTeamModel, requesterEmail);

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
        public async Task AcceptInviteAsync(string teamId, string userId, string requesterId)
        {
            if (userId != requesterId)
            {
                throw new Exception("Requester ID does not match user ID.");
            }

            ObjectId? previousTeamId = await userRepository.SetCurrentTeamAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            if (previousTeamId != null)
            {
                await userRepository.RemoveTeamAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
                await teamRepository.RemoveUserAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId));
            }
            await teamRepository.AcceptUserAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId));
        }

        // =============================== DECLINE INVITE / LEAVE TEAM ==================================
        public async Task DeclineTeamAsync(string teamId, string userId, string requesterId)
        {
            if (userId != requesterId)
            {
                throw new Exception("Requester ID does not match user ID.");
            }

            Team team = await teamRepository.GetTeamAsync(ObjectId.Parse(teamId));

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id == ObjectId.Parse(requesterId) && team.Members.Count > 1)
                {
                    throw new Exception("Team leader cannot leave the team if it is not the last user.");
                }
            }

            await userRepository.RemoveTeamAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            await teamRepository.RemoveUserAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId));
        }

        // =============================== DELETE USER ==================================
        public async Task RemoveUserFromTeamAsync(string teamId, string userId, string requesterId)
        {
            Team team = await teamRepository.GetTeamAsync(ObjectId.Parse(teamId));

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id != ObjectId.Parse(requesterId))
                {
                    throw new Exception("Only team leader can remove users from the team.");
                }
            }

            await userRepository.RemoveTeamAsync(ObjectId.Parse(userId), ObjectId.Parse(teamId));
            await teamRepository.RemoveUserAsync(ObjectId.Parse(teamId), ObjectId.Parse(userId));
        }

        // =============================== ADD USER ==================================
        public async Task AddUserAsync(string teamId, string email, string requesterId)
        {
            Team team = await teamRepository.GetTeamAsync(ObjectId.Parse(teamId));

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id != ObjectId.Parse(requesterId))
                {
                    throw new Exception("Only team leader can add users to the team.");
                }
            }

            ObjectId newUserId = await teamRepository.AddUserAsync(ObjectId.Parse(teamId), email);
            await userRepository.AppendInvitationAsync(newUserId, ObjectId.Parse(teamId));
        }

        // ============================== DELETE TEAM ==============================
        public async Task DeleteTeamAsync(string teamId, string requesterId)
        {
            Team team = await teamRepository.GetTeamAsync(ObjectId.Parse(teamId));

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id != ObjectId.Parse(requesterId))
                {
                    throw new Exception("Only team leader can delete the team.");
                }
            }

            List<ObjectId> memberIds = await teamRepository.DeleteTeamAsync(ObjectId.Parse(teamId));
            for (int i = 0; i < memberIds.Count; i++)
            {
                await userRepository.RemoveTeamAsync(memberIds[i], ObjectId.Parse(teamId));
            }
        }

        // ============================== CHANGE LEADER ==============================
        public async Task ChangeLeaderAsync(string teamId, string newLeaderId, string requesterId)
        {
            Team team = await teamRepository.GetTeamAsync(ObjectId.Parse(teamId));

            for (int i = 0; i < team.Members.Count; i++)
            {
                if (team.Members[i].IsLeader && team.Members[i].Id != ObjectId.Parse(requesterId))
                {
                    throw new Exception("Only team leader can delete the team.");
                }
            }

            await teamRepository.ChangeLeaderAsync(ObjectId.Parse(teamId), ObjectId.Parse(newLeaderId));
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
