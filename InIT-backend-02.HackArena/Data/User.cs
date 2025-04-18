using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(User))]
    [JsonSerializable(typeof(List<User>))]
    [BsonIgnoreExtraElements]
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        [JsonPropertyName("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("first_name")]
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [BsonElement("last_name")]
        [JsonPropertyName("last_name")]
        public string LastName { get; set; }

        [BsonElement("emails")]
        [JsonPropertyName("emails")]
        public List<string> Emails { get; set; }

        [BsonElement("verified")]
        [JsonPropertyName("verified")]
        public bool Verified { get; set; }

        [BsonElement("events")]
        [JsonPropertyName("events")]
        public List<string> EventTags { get; set; }
    }
}
