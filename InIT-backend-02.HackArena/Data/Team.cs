using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(Team))]
    [JsonSerializable(typeof(List<Team>))]
    public record Team(
        [property: BsonId]
        [property: BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [property: BsonElement("_id")]
        ObjectId? Id,

        [property: BsonElement("name")]
        string Name,

        [property: BsonElement("is_verified")]
        bool IsVerified,

        [property: BsonElement("members")]
        List<Member> Members
    );
}
