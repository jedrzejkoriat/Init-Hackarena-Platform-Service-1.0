using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TaskAssignmentsRepository : ITaskAssignmentRepository
    {
        private readonly IMongoCollection<BsonDocument> taskAssignmentsCollection;
        private readonly ILogger<TaskAssignmentsRepository> logger;

        public TaskAssignmentsRepository(IMongoDbClientService mongoDbClientService, ILogger<TaskAssignmentsRepository> logger)
        {
            this.taskAssignmentsCollection = mongoDbClientService.GetTaskAssigmentsCollection();
            this.logger = logger;
        }

        public async Task AddTaskAssignmentAsync(AddTaskAssigmentModel addTaskAssigmentModel)
        {
            TaskAssignment newTaskAssignment = new TaskAssignment
            {
                Id = new ObjectId(),
                Name = addTaskAssigmentModel.Name,
                Content = addTaskAssigmentModel.Content
            };

            await this.taskAssignmentsCollection.InsertOneAsync(newTaskAssignment.ToBsonDocument());
        }

        public async Task<TaskAssignment> GetTaskAssignmentAsync(ObjectId taskAssignmentId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", taskAssignmentId);
            BsonDocument bson = await this.taskAssignmentsCollection.Find(filter).FirstOrDefaultAsync();
            return BsonSerializer.Deserialize<TaskAssignment>(bson);
        }
    }
}
