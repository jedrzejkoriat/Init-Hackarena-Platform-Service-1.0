using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
	public interface IRegisterApiService
	{
		Task<ObjectId> GetUserIdByEmailAsync(string email, string token);
		Task<ObjectId> CreateNewUserAsync(string email, ObjectId teamId, string teamName, bool isLeader = false);
	}
}
