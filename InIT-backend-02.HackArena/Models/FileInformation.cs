using System.Text.Json.Serialization;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Models
{
    public class FileInformation
    {
        [JsonPropertyName("teamId")]
        public string TeamId { get; set; }
        [JsonPropertyName("teamName")]
        public string TeamName { get; set; }
        [JsonPropertyName("dateCreated")]
        public DateTime DateCreated { get; set; }
        [JsonPropertyName("fileSize")]
        public long FileSize { get; set; }
    }
}
