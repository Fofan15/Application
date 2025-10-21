using EventApi.DTOs.Events;
using EventApi.Entities;
using EventApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventApi.Controllers
{
    [ApiController]
    [Route("events")]
    public class EventsController : ControllerBase
    {
        private readonly EventService _eventService;

        public EventsController(EventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPublicEvents()
        {
            var events = await _eventService.GetPublicEventsAsync();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var ev = await _eventService.GetEventByIdAsync(id);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventCreateDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var result = await _eventService.CreateEventAsync(userId, dto);
            return CreatedAtAction(nameof(GetEventById), new { id = result.Id }, result);
        }

        [Authorize]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventUpdateDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var success = await _eventService.UpdateEventAsync(id, userId, dto);
            return success ? NoContent() : Forbid();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var success = await _eventService.DeleteEventAsync(id, userId);
            return success ? NoContent() : Forbid();
        }

        [Authorize]
        [HttpPost("{id}/join")]
        public async Task<IActionResult> JoinEvent(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var success = await _eventService.JoinEventAsync(id, userId);
            return success ? Ok() : BadRequest("Cannot join event");
        }

        [Authorize]
        [HttpPost("{id}/leave")]
        public async Task<IActionResult> LeaveEvent(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var success = await _eventService.LeaveEventAsync(id, userId);
            return success ? Ok() : NotFound("You are not part of this event");
        }
    }
}
