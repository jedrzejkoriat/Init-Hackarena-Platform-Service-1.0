using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Text.Json.Serialization;

namespace InIT_backend_02.HackArena.Data
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class Event
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        [JsonPropertyName("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("eventTag")]
        [JsonPropertyName("eventTag")]
        public string? EventTag { get; set; }

        [BsonElement("name")]
        [JsonPropertyName("name")]
        public NameData Name { get; set; } = new NameData();

        [BsonElement("thumbnail")]
        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { get; set; }

        [BsonElement("registration")]
        [JsonPropertyName("registration")]
        public RegistrationData Registration { get; set; } = new RegistrationData();

        [BsonElement("description")]
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [BsonElement("color")]
        [JsonPropertyName("color")]
        public string? Color { get; set; }

        [BsonElement("eventLogo")]
        [JsonPropertyName("eventLogo")]
        public string? EventLogo { get; set; }

        [BsonElement("timeDate")]
        [JsonPropertyName("timeDate")]
        public TimeData TimeDate { get; set; } = new TimeData();

        [BsonElement("taskData")]
        [JsonPropertyName("taskData")]
        public TaskData? TaskData { get; set; }
    }

    public class NameData
    {
        [BsonElement("url")]
        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [BsonElement("text")]
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    public class RegistrationData
    {
        [BsonElement("date")]
        [JsonPropertyName("date")]
        public DateRange Date { get; set; }

        [BsonElement("url")]
        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }

    public class TimeData
    {
        [BsonElement("start")]
        [JsonPropertyName("start")]
        public DateTime Start { get; set; }

        [BsonElement("end")]
        [JsonPropertyName("end")]
        public DateTime End { get; set; }
    }

    public class DateRange
    {
        [BsonElement("start")]
        [JsonPropertyName("start")]
        public DateTime Start { get; set; }

        [BsonElement("end")]
        [JsonPropertyName("end")]
        public DateTime End { get; set; }
    }

    public class TaskData
    {
        [BsonElement("taskId")]
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonPropertyName("_id")]
        public ObjectId TaskId { get; set; }

        [BsonElement("taskStartDate")]
        [JsonPropertyName("taskStartDate")]
        public DateTime? TaskStartDate { get; set; }

        [BsonElement("taskEndDate")]
        [JsonPropertyName("taskEndDate")]
        public DateTime? TaskEndDate { get; set; }
    }

}
