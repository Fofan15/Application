namespace EventApi.DTOs.Events
{
    public class EventListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public int? Capacity { get; set; }
        public int ParticipantCount { get; set; }
        public bool IsFull { get; set; }
    }
}
