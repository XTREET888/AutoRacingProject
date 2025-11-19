using System.Text.Json.Serialization;

namespace Applications.API.Models
{
    public class Application
    {
        public int Id { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public int EventId { get; set; } // ID события из Events.API

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ApplicationStatus Status { get; set; } = ApplicationStatus.PENDING;
    }

    public enum ApplicationStatus
    {
        PENDING,
        APPROVED,
        REJECTED
    }
}