using System.Text.Json.Serialization;
using System.Xml.Linq;
using InIT_backend_02.HackArena.Data;
using MongoDB.Bson.Serialization.Attributes;

namespace InIT_backend_02.HackArena.Models
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(EventsByDateModel))]
    [JsonSerializable(typeof(List<EventsByDateModel>))]
    public class EventsByDateModel
    {
        public List<EventsModel> Incoming { get; set; }
        public List<EventsModel> Ended { get; set; }
    }

    public class NameDataModel
    {
        public string Text { get; set; }
        public string Url { get; set; }
    }

    public class EventsModel
    {
        public string Id { get; set; }
        public NameDataModel Name { get; set; }
        public string Thumbnail { get; set; }
    }
}
