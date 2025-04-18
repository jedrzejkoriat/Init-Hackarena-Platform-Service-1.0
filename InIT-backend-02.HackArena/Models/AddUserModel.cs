using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(AddUserModel))]
    [JsonSerializable(typeof(List<AddUserModel>))]
    public class AddUserModel
    {
        [JsonPropertyName ("email")]
        public string Email { get; set; }
    }
}
