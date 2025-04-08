using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Data
{
    public record Team(
        [property: BsonId]
        [property: BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        string Id,

        [property: BsonElement("name")]
        string Name,

        [property: BsonElement("is_verified")]
        bool IsVerified,

        [property: BsonElement("members")]
        List<Member> Members
    );
}
