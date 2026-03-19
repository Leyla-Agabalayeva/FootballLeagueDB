using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballLeague.DAL.Entities;

namespace FootballLeague.DAL.Interfaces.Services
{
    public interface IStadiumService
    {
        Task<IEnumerable<Stadium>> GetAllStadiumsAsync();
        Task<Stadium?> GetStadiumByIdAsync(int id);
        Task<Stadium> CreateStadiumAsync(string name, int capacity);
        Task UpdateStadiumAsync(int id, string name, int capacity);
        Task DeleteStadiumAsync(int id);
    }
    public interface ITeamService
    {
        Task<IEnumerable<Team>> GetAllTeamsAsync();
        Task<Team?> GetTeamByIdAsync(int id);
        Task<Team?> GetTeamWithPlayersAsync(int id);
        Task<Team> CreateTeamAsync(string name, int code, int stadiumId);
        Task UpdateTeamAsync(int id, string name, int code, int stadiumId);
        Task DeleteTeamAsync(int id);
    }
    public interface IPlayerService
    {
        Task<IEnumerable<Player>> GetAllPlayersAsync();
        Task<Player?> GetPlayerByIdAsync(int id);
        Task<IEnumerable<Player>> GetPlayersByTeamAsync(int teamId);
        Task<Player> CreatePlayerAsync(int shirtNumber, string firstName, string lastName, int teamId);
        Task UpdatePlayerAsync(int id, int shirtNumber, string firstName, string lastName, int teamId);
        Task DeletePlayerAsync(int id);
        Task<IEnumerable<Player>> GetTopScorersAsync(int count = 10);
    }
    public interface IGameService
    {
        Task<IEnumerable<Game>> GetAllGamesAsync();
        Task<Game?> GetGameByIdAsync(int id);
        Task<Game> CreateGameAsync(
            int weekNumber,
            int homeTeamId,
            int awayTeamId,
            int homeGoals,
            int awayGoals,
            List<(int playerId, int goals)> goalScorers);
        Task DeleteGameAsync(int id);
    }
    public interface IReportService
    {
        Task<IEnumerable<Team>> GetLeagueTableAsync();
        Task<IEnumerable<Team>> GetTopScoringTeamsAsync(int count = 10);
        Task<IEnumerable<Team>> GetMostConcededTeamsAsync(int count = 10);
        Task<IEnumerable<Player>> GetTopScorersAsync(int count = 10);
        Task<Team?> GetTeamStatsAsync(int teamId);
    }

}
