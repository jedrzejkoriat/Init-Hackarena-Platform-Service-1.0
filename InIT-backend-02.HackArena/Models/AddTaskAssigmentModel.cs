using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class AddTaskAssigmentModel
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("content")]
        public string? Content { get; set; }
    }
}
