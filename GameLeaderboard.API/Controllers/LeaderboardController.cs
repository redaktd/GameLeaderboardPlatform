using GameLeaderboard.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLeaderboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaderboardController : ControllerBase
    {
        private readonly ILeaderboardService _leaderboardService;

        public LeaderboardController(ILeaderboardService leaderboardService) => _leaderboardService = leaderboardService;

        [HttpGet("{levelId}")]
        public async Task<IActionResult> Get(
            int levelId,
            [FromQuery] string sortBy = "time",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _leaderboardService.GetLeaderboardAsync(levelId, sortBy, page, pageSize);
            if (result is null)
                return NotFound(new { message = $"Level {levelId} not found." });

            return Ok(result);
        }
    }
}
