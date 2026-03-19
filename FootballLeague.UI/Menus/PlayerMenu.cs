using FootballLeague.DAL.Interfaces.Services;
using FootballLeague.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.UI.Menus
{
    public class PlayerMenu
    {
        private readonly IPlayerService _playerService;
        private readonly ITeamService _teamService;

        public PlayerMenu(IPlayerService playerService, ITeamService teamService)
        {
            _playerService = playerService;
            _teamService = teamService;
        }

        public async Task ShowAsync()
        {
            while (true)
            {
                int choice = ConsoleHelper.ShowMenu("FUTBOLÇU İDARƏETMƏSİ", new[]
                {
                "Bütün futbolçuları göstər",
                "Komandaya görə futbolçuları göstər",
                "Futbolçu əlavə et",
                "Futbolçu yenilə",
                "Futbolçu sil"
            });

                if (choice == 0) break;

                switch (choice)
                {
                    case 1: await ListAllPlayersAsync(); break;
                    case 2: await ListByTeamAsync(); break;
                    case 3: await AddPlayerAsync(); break;
                    case 4: await UpdatePlayerAsync(); break;
                    case 5: await DeletePlayerAsync(); break;
                }
            }
        }

        private async Task ListAllPlayersAsync()
        {
            var players = await _playerService.GetAllPlayersAsync();
            if (!players.Any())
                ConsoleHelper.PrintInfo("Heç bir futbolçu tapılmadı.");
            else
                TablePrinter.PrintPlayerList(players);

            ConsoleHelper.WaitForEnter();
        }
        private async Task ListByTeamAsync()
        {
            var teams = await _teamService.GetAllTeamsAsync();
            if (!teams.Any())
            {
                ConsoleHelper.PrintInfo("Heç bir komanda tapılmadı.");
                ConsoleHelper.WaitForEnter();
                return;
            }
            TablePrinter.PrintTeamList(teams);

            int teamId = ConsoleHelper.ReadInt("Komanda ID", 1);
            var players = await _playerService.GetPlayersByTeamAsync(teamId);

            if (!players.Any())
                ConsoleHelper.PrintInfo("Bu komandada futbolçu tapılmadı.");
            else
                TablePrinter.PrintPlayerList(players);

            ConsoleHelper.WaitForEnter();
        }
        private async Task AddPlayerAsync()
        {
            ConsoleHelper.PrintTitle("YENİ FUTBOLÇU");
            try
            {
                var teams = await _teamService.GetAllTeamsAsync();
                if (!teams.Any())
                {
                    ConsoleHelper.PrintError("Əvvəlcə ən azı bir komanda əlavə edin.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }
                TablePrinter.PrintTeamList(teams);

                int teamId = ConsoleHelper.ReadInt("Komanda ID", 1);
                int shirtNumber = ConsoleHelper.ReadInt("Forma nömrəsi (1–99)", 1, 99);
                string firstName = ConsoleHelper.ReadRequiredString("Ad");
                string lastName = ConsoleHelper.ReadRequiredString("Soyad");

                var player = await _playerService.CreatePlayerAsync(shirtNumber, firstName, lastName, teamId);
                ConsoleHelper.PrintSuccess(
                    $"Futbolçu əlavə edildi → ID: {player.Id}, Ad: {player.FullName}, Forma: {player.ShirtNumber}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }
        private async Task UpdatePlayerAsync()
        {
            ConsoleHelper.PrintTitle("FUTBOLÇU YENİLƏ");
            var players = await _playerService.GetAllPlayersAsync();
            if (!players.Any())
            {
                ConsoleHelper.PrintInfo("Heç bir futbolçu tapılmadı.");
                ConsoleHelper.WaitForEnter();
                return;
            }
            TablePrinter.PrintPlayerList(players);

            try
            {
                int id = ConsoleHelper.ReadInt("Yeniləmək istədiyiniz futbolçunun ID-si", 1);
                var player = await _playerService.GetPlayerByIdAsync(id);
                if (player == null)
                {
                    ConsoleHelper.PrintError($"ID={id} olan futbolçu tapılmadı.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                ConsoleHelper.PrintInfo(
                    $"Mövcud: {player.FullName}  |  Forma: {player.ShirtNumber}  |  Komanda ID: {player.TeamId}");

                var teams = await _teamService.GetAllTeamsAsync();
                TablePrinter.PrintTeamList(teams);

                int shirtNumber = ConsoleHelper.ReadInt("Yeni forma nömrəsi (1–99)", 1, 99);
                string firstName = ConsoleHelper.ReadRequiredString("Yeni ad");
                string lastName = ConsoleHelper.ReadRequiredString("Yeni soyad");
                int teamId = ConsoleHelper.ReadInt("Yeni Komanda ID", 1);

                await _playerService.UpdatePlayerAsync(id, shirtNumber, firstName, lastName, teamId);
                ConsoleHelper.PrintSuccess("Futbolçu uğurla yeniləndi.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }

        private async Task DeletePlayerAsync()
        {
            ConsoleHelper.PrintTitle("FUTBOLÇU SİL");
            var players = await _playerService.GetAllPlayersAsync();
            if (!players.Any())
            {
                ConsoleHelper.PrintInfo("Heç bir futbolçu tapılmadı.");
                ConsoleHelper.WaitForEnter();
                return;
            }
            TablePrinter.PrintPlayerList(players);

            try
            {
                int id = ConsoleHelper.ReadInt("Silmək istədiyiniz futbolçunun ID-si", 1);
                var player = await _playerService.GetPlayerByIdAsync(id);
                if (player == null)
                {
                    ConsoleHelper.PrintError($"ID={id} olan futbolçu tapılmadı.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                ConsoleHelper.PrintInfo($"Silinəcək: {player.FullName} (Forma #{player.ShirtNumber})");
                if (ConsoleHelper.ReadYesNo("Əminsiniz?"))
                {
                    await _playerService.DeletePlayerAsync(id);
                    ConsoleHelper.PrintSuccess("Futbolçu silindi.");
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

}
