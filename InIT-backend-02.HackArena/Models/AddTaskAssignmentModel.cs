using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class AddTaskAssignmentModel
    {
        [JsonPropertyName("taskName")]
        public string? TaskName { get; set; }
        [JsonPropertyName("taskContent")]
        public string? TaskContent { get; set; }

        [JsonPropertyName("eventTag")]
        public string? EventTag { get; set; }
        [JsonPropertyName("taskStartDate")]
        public string? TaskStartDate { get; set; }

        [JsonPropertyName("taskEndDate")]
        public string? TaskEndDate { get; set; }
    }
}
