using FootballLeague.DAL.Data;
using FootballLeague.DAL.Entities;
using FootballLeague.DAL.Interfaces.Reposiries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.DAL.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly AppDbContext _context;

        public TeamRepository(AppDbContext context)
            => _context = context;

        public async Task<Team?> GetByIdAsync(int id)
            => await _context.Teams.FindAsync(id);

        public async Task<IEnumerable<Team>> GetAllAsync()
            => await _context.Teams.ToListAsync();

        public async Task<IEnumerable<Team>> GetAllWithStadiumAsync()
            => await _context.Teams
                             .Include(t => t.Stadium)
                             .ToListAsync();

        public async Task<Team?> GetWithPlayersAsync(int id)
            => await _context.Teams
                             .Include(t => t.Players)
                             .Include(t => t.Stadium)
                             .FirstOrDefaultAsync(t => t.Id == id);

        public async Task AddAsync(Team team)
        {
            await _context.Teams.AddAsync(team);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Team team)
        {
            _context.Teams.Update(team);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Team team)
        {
            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Teams.AnyAsync(t => t.Id == id);

        public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
        {
            var query = _context.Teams.Where(t => t.Name == name);
            if (excludeId.HasValue)
                query = query.Where(t => t.Id != excludeId.Value);
            return !await query.AnyAsync();
        }

        public async Task<bool> IsCodeUniqueAsync(int code, int? excludeId = null)
        {
            var query = _context.Teams.Where(t => t.Code == code);
            if (excludeId.HasValue)
                query = query.Where(t => t.Id != excludeId.Value);
            return !await query.AnyAsync();
        }
    }

}
