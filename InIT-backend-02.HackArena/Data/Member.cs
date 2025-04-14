using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(Member))]
    [JsonSerializable(typeof(List<Member>))]
    public class Member
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public ObjectId? Id { get; set; }

        [BsonElement("name")]
        public string? Name { get; set; }

        [BsonElement("last_name")]
        public string? LastName { get; set; }

        [BsonElement("email")]
        public string Email { get; set; } = string.Empty;

        [BsonElement("is_leader")]
        public bool IsLeader { get; set; }

        [BsonElement("status")]
        public string Status { get; set; } = "invited"; // domyślny status
    }
}
