namespace GameLeaderboard.API.DTOs
{
    public record RegisterDto(string Username, string Email, string Password);
    public record LoginDto(string Email, string Password);
    public record AuthResponseDto(string Token, string Username, int PlayerId);
    public record SubmitScoreDto(
        int LevelId,
        float TimeSeconds,
        int Deaths,
        int Score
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
