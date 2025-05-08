using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Data
{
    public class TaskSubmission
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        [JsonPropertyName("_id")]
        public ObjectId? Id { get; set; } = null;

        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("teamId")]
        [JsonPropertyName("teamId")]
        public ObjectId? TeamId { get; set; } = null;

        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("taskId")]
        [JsonPropertyName("taskId")]
        public ObjectId? TaskId { get; set; } = null;

        [BsonElement("submissionDate")]
        [JsonPropertyName("submissionDate")]
        public string? SubmissionDate { get; set; } = null;

        [BsonElement("answer")]
        [JsonPropertyName("answer")]
        public string? Answer { get; set; } = null;

        [BsonElement("score")]
        [JsonPropertyName("score")]
        public long? Score { get; set; } = null;

        [BsonElement("isValid")]
        [JsonPropertyName("isValid")]
        public bool IsValid { get; set; } = false;

        [BsonElement("message")]
        [JsonPropertyName("message")]
        public string? Message { get; set; } = null;
    }
}
