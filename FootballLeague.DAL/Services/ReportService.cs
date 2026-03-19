using FootballLeague.DAL.Entities;
using FootballLeague.DAL.Interfaces.Reposiries;
using FootballLeague.DAL.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.DAL.Services
{
    public class ReportService : IReportService
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IPlayerRepository _playerRepository;

        public ReportService(ITeamRepository teamRepository, IPlayerRepository playerRepository)
        {
            _teamRepository = teamRepository;
            _playerRepository = playerRepository;
        }
        public async Task<IEnumerable<Team>> GetLeagueTableAsync()
        {
            var teams = await _teamRepository.GetAllWithStadiumAsync();
            return teams
                .OrderByDescending(t => t.Points)
                .ThenByDescending(t => t.GoalDifference)
                .ThenByDescending(t => t.GoalsScored);
        }
        public async Task<IEnumerable<Team>> GetTopScoringTeamsAsync(int count = 10)
        {
            var teams = await _teamRepository.GetAllAsync();
            return teams
                .OrderByDescending(t => t.GoalsScored)
                .Take(count);
        }
        public async Task<IEnumerable<Team>> GetMostConcededTeamsAsync(int count = 10)
        {
            var teams = await _teamRepository.GetAllAsync();
            return teams
                .OrderByDescending(t => t.GoalsConceded)
                .Take(count);
        }
        public async Task<IEnumerable<Player>> GetTopScorersAsync(int count = 10)
            => await _playerRepository.GetTopScorersAsync(count);
        public async Task<Team?> GetTeamStatsAsync(int teamId)
            => await _teamRepository.GetWithPlayersAsync(teamId);
    }

}
