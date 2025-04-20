using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
	public class GetUserModel
	{
		[JsonPropertyName("userId")]
		public string? UserId { get; set; }
	}
}
