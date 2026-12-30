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

            // MinPlausibleTimeSeconds starts deliberately loose so no legitimate run is
            // rejected. Tighten each value once real completion times are on record.
            modelBuilder.Entity<Level>().HasData(
                new Level { Id = 1, Name = "Level 1", OrderIndex = 1, MinPlausibleTimeSeconds = 3f },
                new Level { Id = 2, Name = "Level 2", OrderIndex = 2, MinPlausibleTimeSeconds = 3f },
                new Level { Id = 3, Name = "Level 3", OrderIndex = 3, MinPlausibleTimeSeconds = 3f },
                new Level { Id = 4, Name = "Level 4", OrderIndex = 4, MinPlausibleTimeSeconds = 3f },
                new Level { Id = 5, Name = "Level 5", OrderIndex = 5, MinPlausibleTimeSeconds = 3f },
                new Level { Id = 6, Name = "Level 6", OrderIndex = 6, MinPlausibleTimeSeconds = 3f },
                new Level { Id = 7, Name = "Level 7", OrderIndex = 7, MinPlausibleTimeSeconds = 3f }
            );
        }
    }
}
