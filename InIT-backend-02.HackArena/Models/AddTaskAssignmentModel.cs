using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class AddTaskAssignmentModel
    {
        [JsonPropertyName("taskName")]
        public string? TaskName { get; set; }
        [JsonPropertyName("taskContent")]
        public string? TaskContent { get; set; }
        [JsonPropertyName("taskRules")]
        public string? TaskRules { get; set; }

        [JsonPropertyName("eventTag")]
        public string? EventTag { get; set; }
        [JsonPropertyName("taskStartDate")]
        public DateTime? TaskStartDate { get; set; }

        [JsonPropertyName("taskEndDate")]
        public DateTime? TaskEndDate { get; set; }
    }
}
