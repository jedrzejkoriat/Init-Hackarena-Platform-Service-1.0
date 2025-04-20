using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    public class Team
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        [JsonPropertyName("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("name")]
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [BsonElement("members")]
        [JsonPropertyName("members")]
        public List<Member> Members { get; set; } = new List<Member>();

        [BsonElement("events")]
        [JsonPropertyName("events")]
        public List<string> EventTags { get; set; } = new List<string>();
    }

    public class Member
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        [JsonPropertyName("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("is_leader")]
        [JsonPropertyName("is_leader")]
        public bool IsLeader { get; set; }

        [BsonElement("status")]
        [JsonPropertyName("status")]
        public string? Status { get; set; }
    }
}
