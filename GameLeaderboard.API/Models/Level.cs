namespace GameLeaderboard.API.Models
{
    public class Level
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int OrderIndex { get; set; }

        public ICollection<GameSession> Sessions { get; set; } = new List<GameSession>();
    }
}
