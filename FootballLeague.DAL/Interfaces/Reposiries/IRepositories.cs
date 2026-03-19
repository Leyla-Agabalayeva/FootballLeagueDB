using FootballLeague.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.DAL.Interfaces.Reposiries
{
    public interface IStadiumRepository
    {
        Task<Stadium?> GetByIdAsync(int id);
        Task<IEnumerable<Stadium>> GetAllAsync();
        Task AddAsync(Stadium stadium);
        Task UpdateAsync(Stadium stadium);
        Task DeleteAsync(Stadium stadium);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Stadium>> GetAllWithTeamsAsync();
    }
    public interface ITeamRepository
    {
        Task<Team?> GetByIdAsync(int id);
        Task<IEnumerable<Team>> GetAllAsync();
        Task AddAsync(Team team);
        Task UpdateAsync(Team team);
        Task DeleteAsync(Team team);
        Task<bool> ExistsAsync(int id);
        Task<Team?> GetWithPlayersAsync(int id);
        Task<IEnumerable<Team>> GetAllWithStadiumAsync();
        Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);
        Task<bool> IsCodeUniqueAsync(int code, int? excludeId = null);
    }
    public interface IPlayerRepository
    {
        Task<Player?> GetByIdAsync(int id);
        Task<IEnumerable<Player>> GetAllAsync();
        Task AddAsync(Player player);
        Task UpdateAsync(Player player);
        Task DeleteAsync(Player player);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Player>> GetByTeamAsync(int teamId);
        Task<IEnumerable<Player>> GetTopScorersAsync(int count = 10);
        Task<bool> IsShirtNumberUniqueInTeamAsync(int teamId, int shirtNumber, int? excludeId = null);
    }
    public interface IGameRepository
    {
        Task<Game?> GetByIdAsync(int id);
        Task<IEnumerable<Game>> GetAllAsync();
        Task AddAsync(Game game);
        Task UpdateAsync(Game game);
        Task DeleteAsync(Game game);
        Task<bool> ExistsAsync(int id);
        Task<Game?> GetWithDetailsAsync(int id);
        Task<IEnumerable<Game>> GetAllWithDetailsAsync();
        Task<IEnumerable<Game>> GetByWeekAsync(int weekNumber);
        Task<IEnumerable<Game>> GetByTeamAsync(int teamId);
        Task AddGameGoalAsync(GameGoal gameGoal);
    }

}
