using System.Text.Json.Serialization;
using System.Xml.Linq;
using InIT_backend_02.HackArena.Data;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Models
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(IncomingAndEndedEvents))]
    [JsonSerializable(typeof(List<IncomingAndEndedEvents>))]
    public class IncomingAndEndedEvents
    {
        public List<EventsModel> Incoming { get; set; } = new List<EventsModel>();
        public List<EventsModel> Ended { get; set; } = new List<EventsModel>();
    }

    public class NameDataModel
    {
        public string Text { get; set; }
        public string Url { get; set; }
    }

    public class EventsModel
    {
        public string Id { get; set; }
        public NameDataModel Name { get; set; } = new NameDataModel();
        public string Thumbnail { get; set; }
    }
}
