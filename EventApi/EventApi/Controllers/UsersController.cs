using EventApi.Entities;
using EventApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventApi.Controllers
{
    [ApiController]
    [Route("users/me")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet("events")]
        public async Task<IActionResult> GetMyEvents()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var events = await _userService.GetUserEventsAsync(userId);

            if (!events.Any())
            {
                return Ok(new
                {
                    message = "You are not part of any events yet. Explore public events and join.",
                    events = new List<object>()
                });
            }

            return Ok(events);
        }
    }
}
