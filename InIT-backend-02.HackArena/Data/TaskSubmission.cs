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
        public ObjectId Id { get; set; }

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("teamId")]
        [JsonPropertyName("teamId")]
        public ObjectId TeamId { get; set; }

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("taskId")]
        [JsonPropertyName("taskId")]
        public ObjectId TaskId { get; set; }

        [BsonElement("submissionDate")]
        [JsonPropertyName("submissionDate")]
        public string? SubmissionDate { get; set; }

        [BsonElement("answer")]
        [JsonPropertyName("answer")]
        public string? Answer {  get; set; }

        [BsonElement("score")]
        [JsonPropertyName("score")]
        public long? Score { get; set; }

        [BsonElement("isValid")]
        [JsonPropertyName("isValid")]
        public bool IsValid { get; set; }

        [BsonElement("message")]
        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}
