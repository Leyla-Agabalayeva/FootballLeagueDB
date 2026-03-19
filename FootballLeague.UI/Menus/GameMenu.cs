using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballLeague.UI.Helpers;
using global::FootballLeague.DAL.Interfaces.Services;

namespace FootballLeague.ConsoleUI.Menus;
    public class GameMenu
    {
        private readonly IGameService _gameService;
        private readonly ITeamService _teamService;
        private readonly IPlayerService _playerService;

        public GameMenu(IGameService gameService, ITeamService teamService, IPlayerService playerService)
        {
            _gameService = gameService;
            _teamService = teamService;
            _playerService = playerService;
        }

        public async Task ShowAsync()
        {
            while (true)
            {
                int choice = ConsoleHelper.ShowMenu("OYUN İDARƏETMƏSİ", new[]
                {
                "Bütün oyunları göstər",
                "Oyun əlavə et",
                "Oyun sil"
            });

                if (choice == 0) break;

                switch (choice)
                {
                    case 1: await ListGamesAsync(); break;
                    case 2: await AddGameAsync(); break;
                    case 3: await DeleteGameAsync(); break;
                }
            }
        }

        private async Task ListGamesAsync()
        {
            var games = await _gameService.GetAllGamesAsync();
            if (!games.Any())
                ConsoleHelper.PrintInfo("Heç bir oyun tapılmadı.");
            else
                TablePrinter.PrintGameList(games);

            ConsoleHelper.WaitForEnter();
        }

        // ── Əlavə ─────────────────────────────────────────

        private async Task AddGameAsync()
        {
            ConsoleHelper.PrintTitle("YENİ OYUN");
            try
            {
                var teams = await _teamService.GetAllTeamsAsync();
                if (teams.Count() < 2)
                {
                    ConsoleHelper.PrintError("Oyun üçün ən azı 2 komanda olmalıdır.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }
                TablePrinter.PrintTeamList(teams);

                int weekNumber = ConsoleHelper.ReadInt("Həftə nömrəsi", 1, 99);
                int homeTeamId = ConsoleHelper.ReadInt("Ev sahibi komanda ID", 1);
                int awayTeamId = ConsoleHelper.ReadInt("Qonaq komanda ID", 1);

                if (homeTeamId == awayTeamId)
                {
                    ConsoleHelper.PrintError("Ev sahibi və qonaq komanda eyni ola bilməz.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                int homeGoals = ConsoleHelper.ReadInt("Ev sahibinin qol sayı", 0);
                int awayGoals = ConsoleHelper.ReadInt("Qonağın qol sayı", 0);
                var goalScorers = new List<(int playerId, int goals)>();
                int totalGoals = homeGoals + awayGoals;

                if (totalGoals > 0 && ConsoleHelper.ReadYesNo("Qol atan futbolçuları daxil etmək istəyirsiniz?"))
                {
                    var homePlayers = await _playerService.GetPlayersByTeamAsync(homeTeamId);
                    var awayPlayers = await _playerService.GetPlayersByTeamAsync(awayTeamId);

                    var allPlayers = homePlayers.Concat(awayPlayers).ToList();
                    if (!allPlayers.Any())
                    {
                        ConsoleHelper.PrintInfo("Bu komandaların futbolçusu yoxdur, atlayırıq.");
                    }
                    else
                    {
                        Console.WriteLine();
                        ConsoleHelper.PrintInfo("Qol atan futbolçular (0 daxil etdikdə bitirmək üçün):");
                        TablePrinter.PrintPlayerList(allPlayers);

                        while (true)
                        {
                            int playerId = ConsoleHelper.ReadInt("Futbolçu ID (0 – bitir)", 0);
                            if (playerId == 0) break;

                            bool validPlayer = allPlayers.Any(p => p.Id == playerId);
                            if (!validPlayer)
                            {
                                ConsoleHelper.PrintError("Bu futbolçu bu oyunda iştirak etmir.");
                                continue;
                            }

                            int goalsScored = ConsoleHelper.ReadInt("Bu futbolçunun qol sayı", 1);
                            goalScorers.Add((playerId, goalsScored));
                            ConsoleHelper.PrintSuccess("Əlavə edildi.");
                        }
                    }
                }

                var game = await _gameService.CreateGameAsync(
                    weekNumber, homeTeamId, awayTeamId,
                    homeGoals, awayGoals, goalScorers);

                ConsoleHelper.PrintSuccess(
                    $"Oyun qeydə alındı → ID: {game.Id}, Həftə: {game.WeekNumber}, Nəticə: {game.Result}");
                ConsoleHelper.PrintInfo("Komanda və futbolçu statistikaları yeniləndi.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }
        private async Task DeleteGameAsync()
        {
            ConsoleHelper.PrintTitle("OYUN SİL");
            var games = await _gameService.GetAllGamesAsync();
            if (!games.Any())
            {
                ConsoleHelper.PrintInfo("Heç bir oyun tapılmadı.");
                ConsoleHelper.WaitForEnter();
                return;
            }
            TablePrinter.PrintGameList(games);

            try
            {
                int id = ConsoleHelper.ReadInt("Silmək istədiyiniz oyunun ID-si", 1);
                var game = await _gameService.GetGameByIdAsync(id);
                if (game == null)
                {
                    ConsoleHelper.PrintError($"ID={id} olan oyun tapılmadı.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                ConsoleHelper.PrintInfo(
                    $"Silinəcək: Həftə {game.WeekNumber} | {game.HomeTeam.Name} {game.Result} {game.AwayTeam.Name}");
                ConsoleHelper.PrintInfo("DİQQƏT: Bütün statistikalar geri qaytarılacaq!");

                if (ConsoleHelper.ReadYesNo("Əminsiniz?"))
                {
                    await _gameService.DeleteGameAsync(id);
                    ConsoleHelper.PrintSuccess("Oyun silindi və statistikalar yeniləndi.");
                }
                else
                {
                    ConsoleHelper.PrintInfo("Əməliyyat ləğv edildi.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }
    }