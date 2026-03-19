using FootballLeague.DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FootballLeague.DAL.Entities;
using FootballLeague.DAL.Interfaces.Reposiries;
using FootballLeague.DAL.Interfaces.Services;
using FootballLeague.DAL.Services;
using FootballLeague.DAL.Repositories;


namespace FootballLeague.DAL.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly AppDbContext _context;

        public GameRepository(AppDbContext context)
            => _context = context;

        public async Task<Game?> GetByIdAsync(int id)
            => await _context.Games.FindAsync(id);

        public async Task<IEnumerable<Game>> GetAllAsync()
            => await _context.Games.ToListAsync();

        public async Task<Game?> GetWithDetailsAsync(int id)
            => await _context.Games
                             .Include(g => g.HomeTeam)
                             .Include(g => g.AwayTeam)
                             .Include(g => g.Goals)
                                 .ThenInclude(gg => gg.Player)
                             .FirstOrDefaultAsync(g => g.Id == id);

        public async Task<IEnumerable<Game>> GetAllWithDetailsAsync()
            => await _context.Games
                             .Include(g => g.HomeTeam)
                             .Include(g => g.AwayTeam)
                             .Include(g => g.Goals)
                                 .ThenInclude(gg => gg.Player)
                             .OrderBy(g => g.WeekNumber)
                             .ToListAsync();

        public async Task<IEnumerable<Game>> GetByWeekAsync(int weekNumber)
            => await _context.Games
                             .Include(g => g.HomeTeam)
                             .Include(g => g.AwayTeam)
                             .Where(g => g.WeekNumber == weekNumber)
                             .ToListAsync();

        public async Task<IEnumerable<Game>> GetByTeamAsync(int teamId)
            => await _context.Games
                             .Include(g => g.HomeTeam)
                             .Include(g => g.AwayTeam)
                             .Where(g => g.HomeTeamId == teamId || g.AwayTeamId == teamId)
                             .OrderBy(g => g.WeekNumber)
                             .ToListAsync();

        public async Task AddAsync(Game game)
        {
            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Game game)
        {
            _context.Games.Update(game);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Game game)
        {
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Games.AnyAsync(g => g.Id == id);

        public async Task AddGameGoalAsync(GameGoal gameGoal)
        {
            await _context.GameGoals.AddAsync(gameGoal);
            await _context.SaveChangesAsync();
        }
    }

}
