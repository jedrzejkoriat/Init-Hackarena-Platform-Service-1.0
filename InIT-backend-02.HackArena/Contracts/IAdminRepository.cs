using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface IAdminRepository
    {
        Task<bool> IsAdminAsync(ObjectId adminId);
    }
}
