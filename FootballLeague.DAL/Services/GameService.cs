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
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly IPlayerRepository _playerRepository;
        public GameService(
            IGameRepository gameRepository,
            ITeamRepository teamRepository,
            IPlayerRepository playerRepository)
        {
            _gameRepository = gameRepository;
            _teamRepository = teamRepository;
            _playerRepository = playerRepository;
        }

        public async Task<IEnumerable<Game>> GetAllGamesAsync()
            => await _gameRepository.GetAllWithDetailsAsync();

        public async Task<Game?> GetGameByIdAsync(int id)
            => await _gameRepository.GetWithDetailsAsync(id);

        public async Task<Game> CreateGameAsync(
            int weekNumber,
            int homeTeamId,
            int awayTeamId,
            int homeGoals,
            int awayGoals,
            List<(int playerId, int goals)> goalScorers)
        {
            if (homeTeamId == awayTeamId)
                throw new ArgumentException("Ev sahibi və qonaq komanda eyni ola bilməz.");

            if (homeGoals < 0 || awayGoals < 0)
                throw new ArgumentException("Qol sayı mənfi ola bilməz.");

            var homeTeam = await _teamRepository.GetByIdAsync(homeTeamId)
                ?? throw new InvalidOperationException($"Ev sahibi komanda (ID={homeTeamId}) tapılmadı.");

            var awayTeam = await _teamRepository.GetByIdAsync(awayTeamId)
                ?? throw new InvalidOperationException($"Qonaq komanda (ID={awayTeamId}) tapılmadı.");

            // Qol atanların cəmi ümumi qoldan çox ola bilməz
            int totalByScorers = goalScorers.Sum(gs => gs.goals);
            if (totalByScorers > homeGoals + awayGoals)
                throw new ArgumentException(
                    $"Qol atanların cəmi ({totalByScorers}) ümumi qol sayından ({homeGoals + awayGoals}) çox ola bilməz.");
            var game = new Game
            {
                WeekNumber = weekNumber,
                HomeTeamId = homeTeamId,
                AwayTeamId = awayTeamId,
                HomeGoals = homeGoals,
                AwayGoals = awayGoals
            };

            await _gameRepository.AddAsync(game);
            foreach (var (playerId, goals) in goalScorers)
            {
                if (goals <= 0) continue;

                var player = await _playerRepository.GetByIdAsync(playerId)
                    ?? throw new InvalidOperationException($"ID={playerId} olan futbolçu tapılmadı.");
                if (player.TeamId != homeTeamId && player.TeamId != awayTeamId)
                    throw new InvalidOperationException(
                        $"Futbolçu '{player.FullName}' bu oyunda iştirak etmir.");

                var gameGoal = new GameGoal
                {
                    GameId = game.Id,
                    PlayerId = playerId,
                    GoalsScored = goals
                };

                await _gameRepository.AddGameGoalAsync(gameGoal);
                player.Goals += goals;
                await _playerRepository.UpdateAsync(player);
            }
            await UpdateTeamStatisticsAsync(homeTeam, awayTeam, homeGoals, awayGoals);

            return game;
        }

        public async Task DeleteGameAsync(int id)
        {
            var game = await _gameRepository.GetWithDetailsAsync(id)
                ?? throw new InvalidOperationException($"ID={id} olan oyun tapılmadı.");
            foreach (var gg in game.Goals)
            {
                var player = await _playerRepository.GetByIdAsync(gg.PlayerId);
                if (player != null)
                {
                    player.Goals = Math.Max(0, player.Goals - gg.GoalsScored);
                    await _playerRepository.UpdateAsync(player);
                }
            }
            var homeTeam = await _teamRepository.GetByIdAsync(game.HomeTeamId);
            var awayTeam = await _teamRepository.GetByIdAsync(game.AwayTeamId);

            if (homeTeam != null && awayTeam != null)
                await ReverseTeamStatisticsAsync(homeTeam, awayTeam, game.HomeGoals, game.AwayGoals);

            await _gameRepository.DeleteAsync(game);
        }
        private async Task UpdateTeamStatisticsAsync(
            Team homeTeam, Team awayTeam, int homeGoals, int awayGoals)
        {
            homeTeam.GoalsScored += homeGoals;
            homeTeam.GoalsConceded += awayGoals;
            awayTeam.GoalsScored += awayGoals;
            awayTeam.GoalsConceded += homeGoals;

            if (homeGoals > awayGoals)
            {
                homeTeam.Wins++;
                awayTeam.Losses++;
            }
            else if (homeGoals < awayGoals)
            {
                awayTeam.Wins++;
                homeTeam.Losses++;
            }
            else
            {
                homeTeam.Draws++;
                awayTeam.Draws++;
            }

            await _teamRepository.UpdateAsync(homeTeam);
            await _teamRepository.UpdateAsync(awayTeam);
        }
        private async Task ReverseTeamStatisticsAsync(
            Team homeTeam, Team awayTeam, int homeGoals, int awayGoals)
        {
            homeTeam.GoalsScored = Math.Max(0, homeTeam.GoalsScored - homeGoals);
            homeTeam.GoalsConceded = Math.Max(0, homeTeam.GoalsConceded - awayGoals);
            awayTeam.GoalsScored = Math.Max(0, awayTeam.GoalsScored - awayGoals);
            awayTeam.GoalsConceded = Math.Max(0, awayTeam.GoalsConceded - homeGoals);

            if (homeGoals > awayGoals)
            {
                homeTeam.Wins = Math.Max(0, homeTeam.Wins - 1);
                awayTeam.Losses = Math.Max(0, awayTeam.Losses - 1);
            }
            else if (homeGoals < awayGoals)
            {
                awayTeam.Wins = Math.Max(0, awayTeam.Wins - 1);
                homeTeam.Losses = Math.Max(0, homeTeam.Losses - 1);
            }
            else
            {
                homeTeam.Draws = Math.Max(0, homeTeam.Draws - 1);
                awayTeam.Draws = Math.Max(0, awayTeam.Draws - 1);
            }

            await _teamRepository.UpdateAsync(homeTeam);
            await _teamRepository.UpdateAsync(awayTeam);
        }
    }

}
