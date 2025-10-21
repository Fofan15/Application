using Microsoft.Extensions.Logging;

namespace EventApi.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();
        public ICollection<Participant> Participations { get; set; } = new List<Participant>();
    }
}
