using GameLeaderboard.API.Data;
using GameLeaderboard.API.DTOs;
using GameLeaderboard.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameLeaderboard.API.Services
{
    public interface ILeaderboardService
    {
        Task<LeaderboardDto?> GetLeaderboardAsync(int levelId, string sortBy, int page, int pageSize);
    }
    public class LeaderboardService : ILeaderboardService
    {
        private readonly AppDbContext _db;

        public LeaderboardService(AppDbContext db) => _db = db;

        public async Task<LeaderboardDto?> GetLeaderboardAsync(int levelId, string sortBy = "time", int page = 1, int pageSize = 20)
        {
            var level = await _db.Levels.FindAsync(levelId);
            if (level == null) return null;

            var sessions = await _db.GameSessions.Where(s => s.LevelId == levelId).Include(s => s.Player).ToListAsync();
            var bestPerPlayer = sessions.GroupBy(s => s.PlayerId).Select(g => sortBy switch
            {
                "score" => g.OrderByDescending(s => s.Score).First(),
                "deaths" => g.OrderBy(s => s.Deaths).First(),
                _ => g.OrderBy(s => s.TimeSeconds).First()
            });

            var sorted = (sortBy switch
            {
                "score" => bestPerPlayer.OrderByDescending(s => s.Score),
                "deaths" => bestPerPlayer.OrderBy(s => s.Deaths),
                _ => bestPerPlayer.OrderBy(s => s.TimeSeconds)
            }).Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var entries = sorted.Select(s => new LeaderboardEntryDto(
                PlayerId: s.PlayerId,
                Username: s.Player.Username,
                TimeSeconds: s.TimeSeconds,
                Deaths: s.Deaths,
                Score: s.Score,
                SubmittedAt: s.SubmittedAt
            ));
            return new LeaderboardDto(levelId, level.Name, sortBy, entries);
        }
    }
}
