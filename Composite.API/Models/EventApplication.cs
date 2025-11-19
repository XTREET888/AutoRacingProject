namespace Composite.API.Models
{
    public class EventApplication
    {
        public int ApplicationId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        // Данные из Events.API
        public string EventTitle { get; set; } = string.Empty;
        public string EventLocation { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
    }
}