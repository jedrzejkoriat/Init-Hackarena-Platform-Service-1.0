using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(Team))]
    [JsonSerializable(typeof(List<Team>))]
    public class Team
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public ObjectId? Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("is_verified")]
        public bool IsVerified { get; set; }

        [BsonElement("members")]
        public List<Member> Members { get; set; }
    }
}
