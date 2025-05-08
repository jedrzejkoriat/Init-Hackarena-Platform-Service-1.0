using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;
using InIT_backend_02.HackArena.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace InIT_backend_02.HackArena.Repositories
{
    public class TaskSubmissionRepository : ITaskSubmissionRepository
    {
        private readonly ILogger<TaskSubmissionRepository> logger;
        private readonly IMongoCollection<BsonDocument> taskSubmissionsCollection;

        public TaskSubmissionRepository(IMongoDbClientService mongoDbClientService, ILogger<TaskSubmissionRepository> logger)
        {
            this.taskSubmissionsCollection = mongoDbClientService.GetTaskSubmissionsCollection();
            this.logger = logger;
        }

        public async Task<TaskModel> AddTaskSubbmissionAsync(AddTaskSubmissionModel addTaskSubmissionModel, ObjectId teamId, ObjectId taskId, string eventTag)
        {
            if ((await GetTaskSubmissionsAsync(teamId)).Any(x => DateTime.Parse(x.SubmissionDate).AddHours(1) > DateTime.Now))
            {
                throw new Exception("Less than an hour passed from last submission.");
            }

            TaskModel taskModel = TaskConfig.CheckAnswer(addTaskSubmissionModel.Answer, eventTag);

            TaskSubmission newTaskSubmission = new TaskSubmission
            {
                Id = ObjectId.GenerateNewId(),
                TeamId = teamId,
                TaskId = taskId,
                SubmissionDate = DateTime.Now.ToString("o"),
                Answer = addTaskSubmissionModel.Answer,
                Score = taskModel.Score,
                IsValid = taskModel.IsValid,
                Message = taskModel.Message
            };

            await this.taskSubmissionsCollection.InsertOneAsync(newTaskSubmission.ToBsonDocument());
            return taskModel;
        }

        public async Task<TaskSubmission?> GetBestTaskSubmissionAsync(ObjectId teamId, ObjectId taskId, bool isHigherBetter)
        {
            var taskSubmissions = await GetTaskSubmissionsAsync(teamId);

            var closestSubmission = taskSubmissions
                .Where(x => x.TaskId == taskId && DateTime.Parse(x.SubmissionDate).AddHours(1) > DateTime.Now)
                .OrderByDescending(x => DateTime.Parse(x.SubmissionDate))
                .FirstOrDefault();

            TaskSubmission? bestSubmission;

            if (isHigherBetter)
            {
                bestSubmission = taskSubmissions
                    .Where(x => x.TaskId == taskId && x.Score > 0)
                    .OrderByDescending(x => x.Score)
                    .FirstOrDefault();
            }
            else
            {
                bestSubmission = taskSubmissions
                    .Where(x => x.TaskId == taskId && x.Score > 0)
                    .OrderBy(x => x.Score)
                    .FirstOrDefault();
            }

            if (bestSubmission == null)
            {
                bestSubmission = new TaskSubmission
                {
                    Id = null,
                    TeamId = null,
                    TaskId = null,
                    SubmissionDate = DateTime.Now.ToString("o"),
                    Answer = null,
                    Score = 0,
                    IsValid = false,
                    Message = "Brak wcześniejszych rozwiązań",
                };
            }

            if (bestSubmission != null && closestSubmission != null)
            {
                bestSubmission.SubmissionDate = DateTime.Parse(closestSubmission.SubmissionDate).AddHours(1).ToString("o");
            }

            return bestSubmission;
        }


        private async Task<List<TaskSubmission>> GetTaskSubmissionsAsync(ObjectId teamId)
        {
            FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("teamId", teamId);
            List<BsonDocument> taskSubmissions = await this.taskSubmissionsCollection.Find(filter).ToListAsync();
            return taskSubmissions.Select(bson => BsonSerializer.Deserialize<TaskSubmission>(bson)).ToList();
        }
    }
}
