using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class AddTaskSubmissionModel
    {
        [JsonPropertyName("answer")]
        public string? Answer {  get; set; }
    }
}
