using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITaskSubmissionRepository
    {
        Task<TaskModel> AddTaskSubbmissionAsync(AddTaskSubmissionModel addTaskSubmissionModel, ObjectId teamId, ObjectId taskId, string eventTag);
        Task<TaskSubmission?> GetBestTaskSubmissionAsync(ObjectId teamId, ObjectId taskId, bool isHigherBetter);
    }
}
