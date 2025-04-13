using System.Text.Json.Serialization;
using InIT_backend_02.HackArena.Data;

namespace InIT_backend_02.HackArena.Configuration
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(Team))]
    [JsonSerializable(typeof(List<Team>))]
    public partial class AppJsonContext : JsonSerializerContext
    {
    }
}
