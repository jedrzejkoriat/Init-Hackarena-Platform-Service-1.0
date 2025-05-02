using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITaskSubmissionRepository
    {
        Task AddTaskSubbmissionAsync(AddTaskSubmissionModel addTaskSubmissionModel, ObjectId teamId, ObjectId taskId, string eventTag);
    }
}
