using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    public record Invitation(
        [property: BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        string TeamId,

        [property: BsonElement("teamName")]
        string TeamName
    );
}
