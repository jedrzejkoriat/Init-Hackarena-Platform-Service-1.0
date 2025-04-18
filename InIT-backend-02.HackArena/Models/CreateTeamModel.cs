using InIT_backend_02.HackArena.Data;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(CreateTeamModel))]
    [JsonSerializable(typeof(List<CreateTeamModel>))]
    public class CreateTeamModel
    {
        public string TeamName { get; set; }
        public List<string> Emails { get; set; }
        public string? EventTag { get; set; }
    }
}
