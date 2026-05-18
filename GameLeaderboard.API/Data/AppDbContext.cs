using GameLeaderboard.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameLeaderboard.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Player> Players => Set<Player>();
        public DbSet<Level> Levels => Set<Level>();
        public DbSet<GameSession> GameSessions => Set<GameSession>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Player>().HasIndex(p => p.Username).IsUnique();
            modelBuilder.Entity<Player>().HasIndex(p => p.Email).IsUnique();

            modelBuilder.Entity<GameSession>().HasOne(s => s.Player).WithMany(p => p.Sessions).HasForeignKey(s => s.PlayerId);
            modelBuilder.Entity<GameSession>().HasOne(s => s.Level).WithMany(l => l.Sessions).HasForeignKey(s => s.LevelId);

            modelBuilder.Entity<Level>().HasData(
                new Level { Id = 1, Name = "Level 1", OrderIndex = 1 },
                new Level { Id = 2, Name = "Level 2", OrderIndex = 2 },
                new Level { Id = 3, Name = "Level 3", OrderIndex = 3 },
                new Level { Id = 4, Name = "Level 4", OrderIndex = 4 },
                new Level { Id = 5, Name = "Level 5", OrderIndex = 5 }
            );
        }
    }
}
