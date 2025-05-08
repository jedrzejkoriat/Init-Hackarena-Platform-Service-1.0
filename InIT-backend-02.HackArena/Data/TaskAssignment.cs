using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Data
{
    public class TaskAssignment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("taskName")]
        [JsonPropertyName("taskName")]
        public string? TaskName { get; set; }

        [BsonElement("taskContent")]
        [JsonPropertyName("taskContent")]
        public string? TaskContent { get; set; }

        [BsonElement("taskRules")]
        [JsonPropertyName("taskRules")]
        public string? TaskRules { get; set; }
    }
}
