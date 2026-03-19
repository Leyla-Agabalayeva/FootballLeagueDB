using FootballLeague.DAL.Interfaces.Services;
using FootballLeague.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.UI.Menus
{
    public class ReportMenu
    {
        private readonly IReportService _reportService;
        private readonly ITeamService _teamService;

        public ReportMenu(IReportService reportService, ITeamService teamService)
        {
            _reportService = reportService;
            _teamService = teamService;
        }

        public async Task ShowAsync()
        {
            while (true)
            {
                int choice = ConsoleHelper.ShowMenu("HESABATLAR VƏ STATİSTİKA", new[]
                {
                "Puan cədvəli (tam sıralama)",
                "Komanda detallı statistikası",
                "Ən çox qol atan komandalar",
                "Ən çox qol yiyən komandalar",
                "Liqada ən çox qol atan futbolçular"
            });

                if (choice == 0) break;

                switch (choice)
                {
                    case 1: await ShowLeagueTableAsync(); break;
                    case 2: await ShowTeamStatsAsync(); break;
                    case 3: await ShowTopScoringTeamsAsync(); break;
                    case 4: await ShowMostConcededTeamsAsync(); break;
                    case 5: await ShowTopScorersAsync(); break;
                }
            }
        }

        private async Task ShowLeagueTableAsync()
        {
            ConsoleHelper.PrintTitle("PUAN CƏDVƏLİ");
            var teams = await _reportService.GetLeagueTableAsync();
            if (!teams.Any())
                ConsoleHelper.PrintInfo("Hələ komanda yoxdur.");
            else
                TablePrinter.PrintLeagueTable(teams);

            ConsoleHelper.WaitForEnter();
        }
        private async Task ShowTeamStatsAsync()
        {
            ConsoleHelper.PrintTitle("KOMANDA STATİSTİKASI");

            var allTeams = await _teamService.GetAllTeamsAsync();
            if (!allTeams.Any())
            {
                ConsoleHelper.PrintInfo("Hələ komanda yoxdur.");
                ConsoleHelper.WaitForEnter();
                return;
            }
            TablePrinter.PrintTeamList(allTeams);

            int teamId = ConsoleHelper.ReadInt("Komanda ID", 1);
            var team = await _reportService.GetTeamStatsAsync(teamId);

            if (team == null)
                ConsoleHelper.PrintError($"ID={teamId} olan komanda tapılmadı.");
            else
                TablePrinter.PrintTeamStats(team);

            ConsoleHelper.WaitForEnter();
        }

        private async Task ShowTopScoringTeamsAsync()
        {
            ConsoleHelper.PrintTitle("ƏN ÇOX QOL ATAN KOMANDALAR");
            var teams = await _reportService.GetTopScoringTeamsAsync();
            if (!teams.Any())
                ConsoleHelper.PrintInfo("Hələ statistika yoxdur.");
            else
                TablePrinter.PrintTeamGoalTable(teams, "Ən çox qol atan komandalar (AQ-ya görə)");

            ConsoleHelper.WaitForEnter();
        }

        private async Task ShowMostConcededTeamsAsync()
        {
            ConsoleHelper.PrintTitle("ƏN ÇOX QOL YİYƏN KOMANDALAR");
            var teams = await _reportService.GetMostConcededTeamsAsync();
            if (!teams.Any())
                ConsoleHelper.PrintInfo("Hələ statistika yoxdur.");
            else
                TablePrinter.PrintTeamGoalTable(teams, "Ən çox qol yiyən komandalar (YQ-ya görə)");

            ConsoleHelper.WaitForEnter();
        }

        private async Task ShowTopScorersAsync()
        {
            ConsoleHelper.PrintTitle("LİQANIN ƏN ÇOX QOL ATAN FUTBOLÇULARI");
            var players = await _reportService.GetTopScorersAsync(20);
            if (!players.Any())
                ConsoleHelper.PrintInfo("Hələ qol statistikası yoxdur.");
            else
                TablePrinter.PrintTopScorers(players);

            ConsoleHelper.WaitForEnter();
        }
    }

}
