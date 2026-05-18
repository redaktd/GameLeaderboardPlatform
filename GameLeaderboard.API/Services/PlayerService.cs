using GameLeaderboard.API.Data;
using GameLeaderboard.API.DTOs;
using GameLeaderboard.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace GameLeaderboard.API.Services
{
    public interface IPlayerService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<PlayerProfileDto?> GetProfileAsync(int playerId);
    }
    public class PlayerService : IPlayerService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public PlayerService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            if (await _db.Players.AnyAsync(p => p.Email == dto.Email))
                return null;

            var player = new Player
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _db.Players.Add(player);
            await _db.SaveChangesAsync();

            return new AuthResponseDto(GenerateToken(player), player.Username, player.Id);
        }
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var player = await _db.Players.FirstOrDefaultAsync(p => p.Email == dto.Email);
            if (player is null || !BCrypt.Net.BCrypt.Verify(dto.Password, player.PasswordHash))
                return null;

            return new AuthResponseDto(GenerateToken(player), player.Username, player.Id);
        }

        public async Task<PlayerProfileDto> GetProfileAsync(int playerId)
        {
            var player = await _db.Players.Include(p=>p.Sessions).ThenInclude(s=>s.Level).FirstOrDefaultAsync(p=>p.Id == playerId);

            if (player is null) return null;

            var bestRuns = player.Sessions.GroupBy(s => s.LevelId).Select(g => new BestRunDto(
                LevelId: g.Key,
                LevelName: g.First().Level.Name,
                BestTime: g.Min(s => s.TimeSeconds),
                BestScore: g.Max(s => s.Score),
                FewestDeaths: g.Min(s => s.Deaths)
                ));
            return new PlayerProfileDto(
                PlayerId: player.Id,
                Username: player.Username,
                MemberSince: player.CreatedAt,
                TotalRuns: player.Sessions.Count,
                BestRuns: bestRuns
                );
        }

        private string GenerateToken(Player player)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, player.Id.ToString()),
                new Claim(ClaimTypes.Name, player.Username)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
