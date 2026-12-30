namespace GameLeaderboard.API.DTOs
{
    public record RegisterDto(string Username, string Email, string Password);
    public record LoginDto(string Email, string Password);
    public record AuthResponseDto(string Token, string Username, int PlayerId);
    // Score is deliberately absent: it is derived server-side from time and deaths.
    public record SubmitScoreDto(
        int LevelId,
        float TimeSeconds,
        int Deaths
    );
    public record LeaderboardEntryDto(
        int PlayerId,
        string Username,
        float TimeSeconds,
        int Deaths,
        int Score,
        DateTime SubmittedAt
    );
    public record LeaderboardDto(
        int LevelId,
        string LevelName,
        string SortedBy,
        IEnumerable<LeaderboardEntryDto> Entries
    );
    public record PlayerProfileDto(
        int PlayerId,
        string Username,
        DateTime MemberSince,
        int TotalRuns,
        IEnumerable<BestRunDto> BestRuns
    );
    public record BestRunDto(
        int LevelId,
        string LevelName,
        float BestTime,
        int BestScore,
        int FewestDeaths
    );
    public record SessionResponseDto(
        int SessionId,
        int LevelId,
        float TimeSeconds,
        int Deaths,
        int Score,
        DateTime SubmittedAt
    );

}
