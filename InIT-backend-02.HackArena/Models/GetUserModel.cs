using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
	[JsonSourceGenerationOptions(WriteIndented = true)]
	[JsonSerializable(typeof(GetUserModel))]
	[JsonSerializable(typeof(List<GetUserModel>))]
	public class GetUserModel
	{
		[JsonPropertyName("id")]
		public string Id { get; set; }
	}
}
