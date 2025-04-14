using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace InIT_backend_02.HackArena.Data
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(User))]
    [JsonSerializable(typeof(List<User>))]
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public ObjectId? Id { get; set; }

        [BsonElement("email")]
        public string Email { get; set; }

        [BsonElement("current_team_id")]
        public ObjectId? CurrentTeamId { get; set; }
        [BsonElement("invitations")]
        public List<ObjectId> Invitations { get; set; }
    }
}
