using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Contracts
{
    public interface ITaskAssignmentRepository
    {
        Task<ObjectId> AddTaskAssignmentAsync(AddTaskAssignmentModel addTaskAssigmentModel);
        Task<TaskAssignment> GetTaskAssignmentAsync(ObjectId taskAssignmentId);
    }
}
