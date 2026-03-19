using FootballLeague.DAL.Interfaces.Services;
using FootballLeague.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.UI.Menus
{
    public class TeamMenu
    {
        private readonly ITeamService _teamService;
        private readonly IStadiumService _stadiumService;

        public TeamMenu(ITeamService teamService, IStadiumService stadiumService)
        {
            _teamService = teamService;
            _stadiumService = stadiumService;
        }

        public async Task ShowAsync()
        {
            while (true)
            {
                int choice = ConsoleHelper.ShowMenu("KOMANDA İDARƏETMƏSİ", new[]
                {
                "Bütün komandaları göstər",
                "Komanda əlavə et",
                "Komanda yenilə",
                "Komanda sil"
            });

                if (choice == 0) break;

                switch (choice)
                {
                    case 1: await ListTeamsAsync(); break;
                    case 2: await AddTeamAsync(); break;
                    case 3: await UpdateTeamAsync(); break;
                    case 4: await DeleteTeamAsync(); break;
                }
            }
        }

        private async Task ListTeamsAsync()
        {
            var teams = await _teamService.GetAllTeamsAsync();
            if (!teams.Any())
                ConsoleHelper.PrintInfo("Heç bir komanda tapılmadı.");
            else
                TablePrinter.PrintTeamList(teams);

            ConsoleHelper.WaitForEnter();
        }

        private async Task AddTeamAsync()
        {
            ConsoleHelper.PrintTitle("YENİ KOMANDA");
            try
            {                var stadiums = await _stadiumService.GetAllStadiumsAsync();
                if (!stadiums.Any())
                {
                    ConsoleHelper.PrintError("Əvvəlcə ən azı bir stadion əlavə edin.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }
                TablePrinter.PrintStadiumList(stadiums);

                string name = ConsoleHelper.ReadRequiredString("Komanda adı");
                int code = ConsoleHelper.ReadInt("Komanda kodu (1–99)", 1, 99);
                int stadiumId = ConsoleHelper.ReadInt("Stadion ID", 1);

                var team = await _teamService.CreateTeamAsync(name, code, stadiumId);
                ConsoleHelper.PrintSuccess($"Komanda əlavə edildi → ID: {team.Id}, Ad: {team.Name}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }
        private async Task UpdateTeamAsync()
        {
            ConsoleHelper.PrintTitle("KOMANDA YENİLƏ");
            var teams = await _teamService.GetAllTeamsAsync();
            if (!teams.Any())
            {
                ConsoleHelper.PrintInfo("Heç bir komanda tapılmadı.");
                ConsoleHelper.WaitForEnter();
                return;
            }
            TablePrinter.PrintTeamList(teams);

            try
            {
                int id = ConsoleHelper.ReadInt("Yeniləmək istədiyiniz komandanın ID-si", 1);
                var team = await _teamService.GetTeamByIdAsync(id);
                if (team == null)
                {
                    ConsoleHelper.PrintError($"ID={id} olan komanda tapılmadı.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                ConsoleHelper.PrintInfo($"Mövcud: {team.Name}  |  Kod: {team.Code}  |  Stadion ID: {team.StadiumId}");

                var stadiums = await _stadiumService.GetAllStadiumsAsync();
                TablePrinter.PrintStadiumList(stadiums);

                string name = ConsoleHelper.ReadRequiredString("Yeni ad");
                int code = ConsoleHelper.ReadInt("Yeni kod (1–99)", 1, 99);
                int stadiumId = ConsoleHelper.ReadInt("Yeni Stadion ID", 1);

                await _teamService.UpdateTeamAsync(id, name, code, stadiumId);
                ConsoleHelper.PrintSuccess("Komanda uğurla yeniləndi.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }
        private async Task DeleteTeamAsync()
        {
            ConsoleHelper.PrintTitle("KOMANDA SİL");
            var teams = await _teamService.GetAllTeamsAsync();
            if (!teams.Any())
            {
                ConsoleHelper.PrintInfo("Heç bir komanda tapılmadı.");
                ConsoleHelper.WaitForEnter();
                return;
            }
            TablePrinter.PrintTeamList(teams);

            try
            {
                int id = ConsoleHelper.ReadInt("Silmək istədiyiniz komandanın ID-si", 1);
                var team = await _teamService.GetTeamByIdAsync(id);
                if (team == null)
                {
                    ConsoleHelper.PrintError($"ID={id} olan komanda tapılmadı.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                ConsoleHelper.PrintInfo($"Silinəcək: {team.Name}");
                if (ConsoleHelper.ReadYesNo("Əminsiniz?"))
                {
                    await _teamService.DeleteTeamAsync(id);
                    ConsoleHelper.PrintSuccess("Komanda silindi.");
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
