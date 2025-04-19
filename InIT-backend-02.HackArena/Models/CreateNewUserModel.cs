using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
	[JsonSourceGenerationOptions(WriteIndented = true)]
	[JsonSerializable(typeof(CreateNewUserModel))]
	[JsonSerializable(typeof(List<CreateNewUserModel>))]
	public class CreateNewUserModel
	{
		[JsonPropertyName("email")]
		public string Email { get; set; }
		[JsonPropertyName("teamId")]
		public string TeamId { get; set; }
		[JsonPropertyName("teamName")]
		public string TeamName { get; set; }
	}
}
