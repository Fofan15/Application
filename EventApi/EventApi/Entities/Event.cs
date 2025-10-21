namespace EventApi.Entities
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public int? Capacity { get; set; }
        public bool IsPublic { get; set; } = true;

        public int OrganizerId { get; set; }
        public User Organizer { get; set; }

        public ICollection<Participant> Participants { get; set; } = new List<Participant>();
    }
}
