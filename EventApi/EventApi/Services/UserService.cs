using EventApi.Data;
using EventApi.DTOs.Users;
using Microsoft.EntityFrameworkCore;

namespace EventApi.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserEventDto>> GetUserEventsAsync(int userId)
        {
            var organized = await _context.Events
                .Where(e => e.OrganizerId == userId)
                .Select(e => new UserEventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    DateTime = e.DateTime,
                    Location = e.Location,
                    IsOrganizer = true
                })
                .ToListAsync();

            var participating = await _context.Participants
                .Include(p => p.Event)
                .Where(p => p.UserId == userId && p.Event.OrganizerId != userId)
                .Select(p => new UserEventDto
                {
                    Id = p.Event.Id,
                    Title = p.Event.Title,
                    DateTime = p.Event.DateTime,
                    Location = p.Event.Location,
                    IsOrganizer = false
                })
                .ToListAsync();

            return organized.Concat(participating)
                            .OrderBy(e => e.DateTime)
                            .ToList();
        }
    }
}
