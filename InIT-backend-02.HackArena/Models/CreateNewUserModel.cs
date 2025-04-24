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

		[JsonPropertyName("addNotification")]
		public bool AddNotification { get; set; } = true;
	}
}
