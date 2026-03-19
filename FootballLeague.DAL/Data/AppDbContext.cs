
using FootballLeague.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.DAL.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<Team> Teams { get; set; }
        public DbSet<Stadium> Stadiums { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<GameGoal> GameGoals { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Stadium ───────────────────────────────────────
            modelBuilder.Entity<Stadium>(e =>
            {
                e.HasKey(s => s.Id);
                e.Property(s => s.Name).IsRequired().HasMaxLength(100);
                e.Property(s => s.Capacity).IsRequired();
            });

            // ── Team ──────────────────────────────────────────
            modelBuilder.Entity<Team>(e =>
            {
                e.HasKey(t => t.Id);
                e.HasIndex(t => t.Name).IsUnique();
                e.HasIndex(t => t.Code).IsUnique();
                e.Property(t => t.Name).IsRequired().HasMaxLength(100);
                e.Property(t => t.Code).IsRequired();
                e.Property(t => t.Wins).HasDefaultValue(0);
                e.Property(t => t.Draws).HasDefaultValue(0);
                e.Property(t => t.Losses).HasDefaultValue(0);
                e.Property(t => t.GoalsScored).HasDefaultValue(0);
                e.Property(t => t.GoalsConceded).HasDefaultValue(0);

                e.HasOne(t => t.Stadium)
                 .WithMany(s => s.Teams)
                 .HasForeignKey(t => t.StadiumId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Player ────────────────────────────────────────
            modelBuilder.Entity<Player>(e =>
            {
                e.HasKey(p => p.Id);
                // Eyni komandada eyni forma nömrəsi olmaz
                e.HasIndex(p => new { p.TeamId, p.ShirtNumber }).IsUnique();
                e.Property(p => p.Name).IsRequired().HasMaxLength(50);
                e.Property(p => p.Surname).IsRequired().HasMaxLength(50);
                e.Property(p => p.Goals).HasDefaultValue(0);

                e.HasOne(p => p.Team)
                 .WithMany(t => t.Players)
                 .HasForeignKey(p => p.TeamId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Game ──────────────────────────────────────────
            modelBuilder.Entity<Game>(e =>
            {
                e.HasKey(g => g.Id);

                e.HasOne(g => g.HomeTeam)
                 .WithMany(t => t.HomeGames)
                 .HasForeignKey(g => g.HomeTeamId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(g => g.AwayTeam)
                 .WithMany(t => t.AwayGames)
                 .HasForeignKey(g => g.AwayTeamId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── GameGoal ──────────────────────────────────────
            modelBuilder.Entity<GameGoal>(e =>
            {
                e.HasKey(gg => gg.Id);

                e.HasOne(gg => gg.Game)
                 .WithMany(g => g.Goals)
                 .HasForeignKey(gg => gg.GameId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(gg => gg.Player)
                 .WithMany(p => p.GameGoals)
                 .HasForeignKey(gg => gg.PlayerId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }

}