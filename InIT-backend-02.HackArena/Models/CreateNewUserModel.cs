using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
	public class CreateNewUserModel
	{
		[JsonPropertyName("email")]
		public string? Email { get; set; }
		[JsonPropertyName("teamId")]
		public string? TeamId { get; set; }
		[JsonPropertyName("teamName")]
		public string? TeamName { get; set; }

		[JsonPropertyName("isLeader")]
		public bool IsLeader { get; set; } = false;
	}
}
