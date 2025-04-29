using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class AddTaskAssignmentModel
    {
        [JsonPropertyName("taskName")]
        public string? TaskName { get; set; }
        [JsonPropertyName("taskContent")]
        public string? TaskContent { get; set; }
    }
}
