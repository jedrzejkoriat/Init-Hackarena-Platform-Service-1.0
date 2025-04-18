using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(UserTeamsWithCountModel))]
    [JsonSerializable(typeof(List<UserTeamsWithCountModel>))]
    public class UserTeamsWithCountModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int MembersCount { get; set; }
    }
}
