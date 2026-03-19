using FootballLeague.ConsoleUI.Menus;
using FootballLeague.DAL.Interfaces.Services;
using FootballLeague.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.UI.Menus
{
    public class MainMenu
    {
        private readonly StadiumMenu _stadiumMenu;
        private readonly TeamMenu _teamMenu;
        private readonly PlayerMenu _playerMenu;
        private readonly GameMenu _gameMenu;
        private readonly ReportMenu _reportMenu;

        public MainMenu(
            IStadiumService stadiumService,
            ITeamService teamService,
            IPlayerService playerService,
            IGameService gameService,
            IReportService reportService)
        {
            _stadiumMenu = new StadiumMenu(stadiumService);
            _teamMenu = new TeamMenu(teamService, stadiumService);
            _playerMenu = new PlayerMenu(playerService, teamService);
            _gameMenu = new GameMenu(gameService, teamService, playerService);
            _reportMenu = new ReportMenu(reportService, teamService);
        }

        public async Task RunAsync()
        {
            PrintBanner();

            while (true)
            {
                int choice = ConsoleHelper.ShowMenu("ANA MENYU", new[]
                {
                "Stadionlar",
                "Komandalar",
                "Futbolçular",
                "Oyunlar",
                "Hesabatlar və Statistika"
            });

                if (choice == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n  Görüşənədək! \n");
                    Console.ResetColor();
                    break;
                }

                switch (choice)
                {
                    case 1: await _stadiumMenu.ShowAsync(); break;
                    case 2: await _teamMenu.ShowAsync(); break;
                    case 3: await _playerMenu.ShowAsync(); break;
                    case 4: await _gameMenu.ShowAsync(); break;
                    case 5: await _reportMenu.ShowAsync(); break;
                }
            }
        }

        private static void PrintBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine("   FUTBOL LİQASI İDARƏETMƏ SİSTEMİ   ");
            Console.ResetColor();
        }
    }

}
