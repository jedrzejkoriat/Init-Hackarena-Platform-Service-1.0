using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    public record Member(
        [property: BsonId]
        [property: BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        string? Id,

        [property: BsonElement("name")]
        string? Name,

        [property: BsonElement("last_name")]
        string? LastName,

        [property: BsonElement("email")]
        string Email,

        [property: BsonElement("is_leader")]
        bool IsLeader,

        [property: BsonElement("status")]
        string Status
    );
}
