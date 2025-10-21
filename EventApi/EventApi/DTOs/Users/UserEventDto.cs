namespace EventApi.DTOs.Users
{
    public class UserEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public bool IsOrganizer { get; set; }
    }
}
