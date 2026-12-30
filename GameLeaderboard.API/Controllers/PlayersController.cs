using GameLeaderboard.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GameLeaderboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayersController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public PlayersController(IPlayerService playerService) => _playerService = playerService;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var profile = await _playerService.GetProfileAsync(id);
            if (profile == null)
                return NotFound(new { message = "Player not found."});

            return Ok(profile);
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMyProfile()
        {
            var playerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var profile = await _playerService.GetProfileAsync(playerId);
            return profile is null? NotFound() : Ok(profile);
        }
    }
}
