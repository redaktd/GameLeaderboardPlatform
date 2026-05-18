namespace GameLeaderboard.API.Models
{
    public class GameSession
    {
        public int Id { get; set; }

        //foreign keys
        public int PlayerId { get; set; }
        public int LevelId { get; set; }

        //core metrics
        public float TimeSeconds { get; set; }
        public int Deaths { get; set; }
        public int Score { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        //navigation
        public Player Player { get; set; } = null!;
        public Level Level { get; set; } = null!;
    }
}
