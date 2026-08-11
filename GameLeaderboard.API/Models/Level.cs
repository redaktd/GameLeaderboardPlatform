namespace GameLeaderboard.API.Models
{
    public class Level
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int OrderIndex { get; set; }

        /// <summary>
        /// Fastest time a human could physically achieve on this level. Submissions
        /// below it are rejected as tampering. Tune per level once real times exist.
        /// </summary>
        public float MinPlausibleTimeSeconds { get; set; }

        public ICollection<GameSession> Sessions { get; set; } = new List<GameSession>();
    }
}
