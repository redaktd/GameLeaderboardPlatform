using GameLeaderboard.API.Data;
using GameLeaderboard.API.DTOs;
using GameLeaderboard.API.Models;

namespace GameLeaderboard.API.Services
{
    /// <summary>
    /// Result of a submission attempt. <see cref="Session"/> is set on success,
    /// <see cref="Error"/> on rejection; exactly one of the two is non-null.
    /// </summary>
    public record SubmitSessionResult(SessionResponseDto? Session, string? Error)
    {
        public bool Succeeded => Session is not null;

        public static SubmitSessionResult Ok(SessionResponseDto session) => new(session, null);
        public static SubmitSessionResult Rejected(string error) => new(null, error);
    }

    public interface ISessionService
    {
        Task<SubmitSessionResult> SubmitSessionAsync(int playerId, SubmitScoreDto dto);
    }

    public class SessionService : ISessionService
    {
        private readonly AppDbContext _db;

        public SessionService(AppDbContext db) => _db = db;

        public async Task<SubmitSessionResult> SubmitSessionAsync(int playerId, SubmitScoreDto dto)
        {
            var level = await _db.Levels.FindAsync(dto.LevelId);
            if (level is null)
                return SubmitSessionResult.Rejected($"Level {dto.LevelId} not found.");

            var error = ScoreRules.Validate(dto.TimeSeconds, dto.Deaths, level.MinPlausibleTimeSeconds);
            if (error is not null)
                return SubmitSessionResult.Rejected(error);

            var session = new GameSession
            {
                PlayerId = playerId,
                LevelId = dto.LevelId,
                TimeSeconds = dto.TimeSeconds,
                Deaths = dto.Deaths,
                // Never taken from the client.
                Score = ScoreRules.Calculate(dto.TimeSeconds, dto.Deaths)
            };

            _db.GameSessions.Add(session);
            await _db.SaveChangesAsync();

            return SubmitSessionResult.Ok(new SessionResponseDto(
                SessionId: session.Id,
                LevelId: session.LevelId,
                TimeSeconds: session.TimeSeconds,
                Deaths: session.Deaths,
                Score: session.Score,
                SubmittedAt: session.SubmittedAt
            ));
        }
    }
}
