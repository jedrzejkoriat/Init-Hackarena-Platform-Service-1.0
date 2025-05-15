using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class TaskSubmissionModel
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("teamId")]
        public string TeamId { get; set; } = string.Empty;
        [JsonPropertyName("teamName")]
        public string TeamName { get; set; } = string.Empty;
        [JsonPropertyName("taskId")]
        public string TaskId { get; set; } = string.Empty;
        [JsonPropertyName("submissionDate")]
        public string SubmissionDate { get; set; } = string.Empty;
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;
        [JsonPropertyName("score")]
        public long? Score { get; set; } = null;
        [JsonPropertyName("isValid")]
        public bool IsValid { get; set; } = false;
        [JsonPropertyName("message")]
        public string? Message { get; set; } = null;
    }
}

