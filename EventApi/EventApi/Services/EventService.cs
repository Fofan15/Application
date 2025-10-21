using EventApi.Data;
using EventApi.DTOs.Events;
using EventApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventApi.Services
{
    public class EventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EventListItemDto>> GetPublicEventsAsync()
        {
            return await _context.Events
                .Where(e => e.IsPublic)
                .Include(e => e.Participants)
                .Select(e => new EventListItemDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    DateTime = e.DateTime,
                    Location = e.Location,
                    Capacity = e.Capacity,
                    ParticipantCount = e.Participants.Count,
                    IsFull = e.Capacity.HasValue && e.Participants.Count >= e.Capacity
                })
                .ToListAsync();
        }

        public async Task<EventResponseDto?> GetEventByIdAsync(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Participants).ThenInclude(p => p.User)
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return null;

            return new EventResponseDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                DateTime = ev.DateTime,
                Location = ev.Location,
                Capacity = ev.Capacity,
                IsPublic = ev.IsPublic,
                OrganizerName = ev.Organizer.FullName,
                Participants = ev.Participants.Select(p => p.User.FullName).ToList()
            };
        }

        public async Task<EventResponseDto> CreateEventAsync(int organizerId, EventCreateDto dto)
        {
            var ev = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                DateTime = dto.DateTime,
                Location = dto.Location,
                Capacity = dto.Capacity,
                IsPublic = dto.IsPublic,
                OrganizerId = organizerId
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();

            return new EventResponseDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                DateTime = ev.DateTime,
                Location = ev.Location,
                Capacity = ev.Capacity,
                IsPublic = ev.IsPublic
            };
        }

        public async Task<bool> UpdateEventAsync(int id, int userId, EventUpdateDto dto)
        {
            var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == userId);
            if (ev == null) return false;

            if (dto.Title != null) ev.Title = dto.Title;
            if (dto.Description != null) ev.Description = dto.Description;
            if (dto.DateTime.HasValue) ev.DateTime = dto.DateTime.Value;
            if (dto.Location != null) ev.Location = dto.Location;
            if (dto.Capacity.HasValue) ev.Capacity = dto.Capacity;
            if (dto.IsPublic.HasValue) ev.IsPublic = dto.IsPublic.Value;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEventAsync(int id, int userId)
        {
            var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == userId);
            if (ev == null) return false;

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> JoinEventAsync(int eventId, int userId)
        {
            var ev = await _context.Events.Include(e => e.Participants).FirstOrDefaultAsync(e => e.Id == eventId);
            if (ev == null) return false;

            if (ev.Capacity.HasValue && ev.Participants.Count >= ev.Capacity) return false;
            if (ev.Participants.Any(p => p.UserId == userId)) return true;

            _context.Participants.Add(new Participant { EventId = eventId, UserId = userId });
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> LeaveEventAsync(int eventId, int userId)
        {
            var participant = await _context.Participants
                .FirstOrDefaultAsync(p => p.EventId == eventId && p.UserId == userId);
            if (participant == null) return false;

            _context.Participants.Remove(participant);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
