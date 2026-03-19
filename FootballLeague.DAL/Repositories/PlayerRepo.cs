using FootballLeague.DAL.Entities;
using FootballLeague.DAL.Interfaces.Reposiries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballLeague.DAL.Data;
namespace FootballLeague.Infrastructure.Repositories;

/// <summary>
/// Futbolçu repository implementasiyası
/// </summary>
public class PlayerRepository : IPlayerRepository
{
    private readonly AppDbContext _context;

    public PlayerRepository(AppDbContext context)
        => _context = context;

    public async Task<Player?> GetByIdAsync(int id)
        => await _context.Players
                         .Include(p => p.Team)
                         .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Player>> GetAllAsync()
        => await _context.Players
                         .Include(p => p.Team)
                         .ToListAsync();

    public async Task<IEnumerable<Player>> GetByTeamAsync(int teamId)
        => await _context.Players
                         .Where(p => p.TeamId == teamId)
                         .OrderBy(p => p.ShirtNumber)
                         .ToListAsync();

    public async Task<IEnumerable<Player>> GetTopScorersAsync(int count = 10)
        => await _context.Players
                         .Include(p => p.Team)
                         .Where(p => p.Goals > 0)
                         .OrderByDescending(p => p.Goals)
                         .Take(count)
                         .ToListAsync();

    public async Task AddAsync(Player player)
    {
        await _context.Players.AddAsync(player);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Player player)
    {
        _context.Players.Update(player);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Player player)
    {
        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Players.AnyAsync(p => p.Id == id);

    public async Task<bool> IsShirtNumberUniqueInTeamAsync(int teamId, int shirtNumber, int? excludeId = null)
    {
        var query = _context.Players.Where(p => p.TeamId == teamId && p.ShirtNumber == shirtNumber);
        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);
        return !await query.AnyAsync();
    }
}
