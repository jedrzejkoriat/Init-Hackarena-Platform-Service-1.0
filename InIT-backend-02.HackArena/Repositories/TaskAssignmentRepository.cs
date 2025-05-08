using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TaskAssignmentRepository : ITaskAssignmentRepository
    {
        private readonly IMongoCollection<BsonDocument> taskAssignmentsCollection;
        private readonly ILogger<TaskAssignmentRepository> logger;

        public TaskAssignmentRepository(IMongoDbClientService mongoDbClientService, ILogger<TaskAssignmentRepository> logger)
        {
            this.taskAssignmentsCollection = mongoDbClientService.GetTaskAssigmentsCollection();
            this.logger = logger;
        }

        public async Task<ObjectId> AddTaskAssignmentAsync(AddTaskAssignmentModel addTaskAssigmentModel)
        {
            TaskAssignment newTaskAssignment = new TaskAssignment
            {
                Id = ObjectId.GenerateNewId(),
                TaskName = addTaskAssigmentModel.TaskName,
                TaskContent = addTaskAssigmentModel.TaskContent,
                TaskRules = addTaskAssigmentModel.TaskRules
            };

            await this.taskAssignmentsCollection.InsertOneAsync(newTaskAssignment.ToBsonDocument());
            return newTaskAssignment.Id;
        }

        public async Task<TaskAssignment> GetTaskAssignmentAsync(ObjectId taskAssignmentId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", taskAssignmentId);
            BsonDocument bson = await this.taskAssignmentsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<TaskAssignment>(bson);
        }
    }
}
