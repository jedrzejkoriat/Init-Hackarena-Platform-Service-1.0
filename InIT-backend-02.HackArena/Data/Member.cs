using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    public record Member(
        [property: BsonId]
        [property: BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        string? Id,

        [property: BsonElement("name")]
        string? Name,

        [property: BsonElement("lastName")]
        string? LastName,

        [property: BsonElement("email")]
        string Email,

        [property: BsonElement("isLeader")]
        bool IsLeader,

        [property: BsonElement("status")]
        string Status,

        [property: BsonElement("invitations")]
        List<Invitation> Invitations
    );
}
