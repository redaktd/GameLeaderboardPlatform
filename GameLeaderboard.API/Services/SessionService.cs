using GameLeaderboard.API.Data;
using GameLeaderboard.API.DTOs;
using GameLeaderboard.API.Models;

namespace GameLeaderboard.API.Services
{
    public interface ISessionService
    {
        Task<SessionResponseDto?> SubmitSessionAsync(int playerId, SubmitScoreDto dto);
    }
    public class SessionService : ISessionService
    {
        private readonly AppDbContext _db;

        public SessionService(AppDbContext db) => _db = db;

        public async Task<SessionResponseDto?> SubmitSessionAsync(int playerId, SubmitScoreDto dto)
        {
            var levelExists = await _db.Levels.FindAsync(dto.LevelId) is not null;
            if (!levelExists) return null;

            var session = new GameSession
            {
                PlayerId = playerId,
                LevelId = dto.LevelId,
                TimeSeconds = dto.TimeSeconds,
                Deaths = dto.Deaths,
                Score = dto.Score
            };
            _db.GameSessions.Add(session);
            await _db.SaveChangesAsync();

            return new SessionResponseDto(
                SessionId: session.Id,
                LevelId: session.LevelId,
                TimeSeconds: session.TimeSeconds,
                Deaths: session.Deaths,
                Score: session.Score,
                SubmittedAt: session.SubmittedAt
            );
        }
    }
}
