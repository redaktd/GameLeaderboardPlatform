using GameLeaderboard.API.DTOs;
using GameLeaderboard.API.Hubs;
using GameLeaderboard.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace GameLeaderboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ScoresController : ControllerBase
    {
        private readonly ISessionService _sessionService;
        private readonly ILeaderboardService _leaderboardService;
        private readonly IHubContext<LeaderboardHub> _hubContext;

        public ScoresController(ISessionService sessionService, ILeaderboardService leaderboardService, IHubContext<LeaderboardHub> hubContext)
        {
            _sessionService = sessionService;
            _leaderboardService = leaderboardService;
            _hubContext = hubContext;
        }

        [HttpPost]
        [EnableRateLimiting("score-submission")]
        public async Task<IActionResult> Submit(SubmitScoreDto dto)
        {
            var playerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _sessionService.SubmitSessionAsync(playerId, dto);
            if (!result.Succeeded)
                return BadRequest(new { message = result.Error });

            var updatedLeaderboard = await _leaderboardService.GetLeaderboardAsync(dto.LevelId, "time", 1, 10);

            await _hubContext.Clients.Group($"level-{dto.LevelId}").SendAsync("ScoreSubmitted", updatedLeaderboard);

            return Ok(updatedLeaderboard);
        }
    }
}
