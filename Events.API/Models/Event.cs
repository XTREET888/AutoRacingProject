using System.Text.Json.Serialization;

namespace Events.API.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public string TrackType { get; set; } = string.Empty;
        public int MaxParticipants { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public EventStatus Status { get; set; } = EventStatus.UPCOMING;
    }

    public enum EventStatus
    {
        UPCOMING,
        REGISTRATION_OPEN,
        IN_PROGRESS,
        COMPLETED,
        CANCELLED
    }
}