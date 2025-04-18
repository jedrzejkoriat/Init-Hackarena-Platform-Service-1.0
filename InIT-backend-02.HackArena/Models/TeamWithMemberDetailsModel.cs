using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Models
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(TeamWithMemberDetailsModel))]
    [JsonSerializable(typeof(List<TeamWithMemberDetailsModel>))]
    public class TeamWithMemberDetailsModel
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("members")]
        public List<MemberWithDetails> Members { get; set; }

        [JsonPropertyName("events")]
        public List<EventsWithDetails> Events { get; set; }
    }

    public class MemberWithDetails
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("isLeader")]
        public bool IsLeader { get; set; }

        [JsonPropertyName("isVerified")]
        public bool Verified { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }

    public class EventsWithDetails
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }
    }
}
