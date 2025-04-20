using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class AddUserModel
    {
        [JsonPropertyName ("email")]
        public string? Email { get; set; }
    }
}
