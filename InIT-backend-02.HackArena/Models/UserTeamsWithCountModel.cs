using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    public class UserTeamsWithCountModel
    {
        [JsonPropertyName("_id")]
        public string? Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("membersCount")]
        public int? MembersCount { get; set; }
    }
}
