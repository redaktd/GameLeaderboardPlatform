using GameLeaderboard.API.DTOs;
using GameLeaderboard.API.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GameLeaderboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public AuthController(IPlayerService playerService) =>_playerService = playerService;

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDto dto)
        {
            var result = await _playerService.RegisterAsync(dto);
            if (result is null)
                return Conflict(new { message = "Email is already in use." });

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginDto dto)
        {
            var result = await _playerService.LoginAsync(dto);
            if (result is null)
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(result);
        }
    }
}
