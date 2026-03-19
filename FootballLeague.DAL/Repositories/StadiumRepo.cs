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
    public class StadiumRepository : IStadiumRepository
    {
        private readonly AppDbContext _context;

        public StadiumRepository(AppDbContext context)
            => _context = context;

        public async Task<Stadium?> GetByIdAsync(int id)
            => await _context.Stadiums.FindAsync(id);

        public async Task<IEnumerable<Stadium>> GetAllAsync()
            => await _context.Stadiums.ToListAsync();

        public async Task<IEnumerable<Stadium>> GetAllWithTeamsAsync()
            => await _context.Stadiums
                             .Include(s => s.Teams)
                             .ToListAsync();

        public async Task AddAsync(Stadium stadium)
        {
            await _context.Stadiums.AddAsync(stadium);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Stadium stadium)
        {
            _context.Stadiums.Update(stadium);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Stadium stadium)
        {
            _context.Stadiums.Remove(stadium);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.Stadiums.AnyAsync(s => s.Id == id);
    }

}
