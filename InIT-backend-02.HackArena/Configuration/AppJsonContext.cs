using System.Text.Json.Serialization;
using InIT_backend_02.HackArena.Data;
using InIT_backend_02.HackArena.Models;

namespace InIT_backend_02.HackArena.Configuration
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(Team))]
    [JsonSerializable(typeof(List<Team>))]
    [JsonSerializable(typeof(CreateTeamModel))]
    [JsonSerializable(typeof(AddUserModel))]
    public partial class AppJsonContext : JsonSerializerContext
    {
    }
}
