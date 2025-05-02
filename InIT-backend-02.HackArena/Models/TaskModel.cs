using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class TaskModel
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }
        [JsonPropertyName("score")]
        public long Score { get; set; }
        [JsonPropertyName("isValid")]
        public bool IsValid { get; set; }
    }
}

