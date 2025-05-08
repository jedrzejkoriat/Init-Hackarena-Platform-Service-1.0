using System.Text.Json.Serialization;
using System.Xml.Linq;
using InIT_backend_02.HackArena.Data;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Models
{
    public class IncomingAndEndedEvents
    {
        [JsonPropertyName("incoming")]
        public List<EventsModel> Incoming { get; set; } = new List<EventsModel>();
        [JsonPropertyName("ended")]
        public List<EventsModel> Ended { get; set; } = new List<EventsModel>();
    }

    public class NameDataModel
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }

    public class EventsModel
    {
        [JsonPropertyName("_id")]
        public string? Id { get; set; }
        [JsonPropertyName("name")]
        public NameDataModel Name { get; set; } = new NameDataModel();
        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { get; set; }
        [JsonPropertyName("isLive")]
        public bool IsLive { get; set; } = false;
        [JsonPropertyName("isTaskActive")]
        public bool IsTaskActive { get; set; } = false;
        [JsonPropertyName("taskId")]
        public string? taskId { get; set; } = null;
    }
}
