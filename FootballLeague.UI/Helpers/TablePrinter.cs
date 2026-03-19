using FootballLeague.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.UI.Helpers
{
    public static class TablePrinter
    {
        // ── Puan cədvəli ──────────────────────────────────

        public static void PrintLeagueTable(IEnumerable<Team> teams)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine();
            Console.WriteLine("  {0,-25} {1,4} {2,4} {3,4} {4,4} {5,5} {6,5} {7,5} {8,4}",
                "Komanda", "O", "G", "H", "M", "AQ", "YQ", "AVR", "X");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 66));
            Console.ResetColor();

            int rank = 1;
            foreach (var t in teams)
            {
                Console.ForegroundColor = rank <= 3 ? ConsoleColor.Green : ConsoleColor.White;
                Console.WriteLine("  {0,-25} {1,4} {2,4} {3,4} {4,4} {5,5} {6,5} {7,5} {8,4}",
                    $"{rank}. {t.Name}",
                    t.GamesPlayed, t.Wins, t.Draws, t.Losses,
                    t.GoalsScored, t.GoalsConceded, t.GoalDifference, t.Points);
                Console.ResetColor();
                rank++;
            }
            Console.WriteLine();
        }

        // ── Komanda statistikası ──────────────────────────

        public static void PrintTeamStats(Team team)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  ═══ {team.Name} — Statistika ═══");
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,-25} {1,4} {2,4} {3,4} {4,4} {5,5} {6,5} {7,5} {8,4}",
                "Komanda", "O", "G", "H", "M", "AQ", "YQ", "AVR", "X");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 66));
            Console.ResetColor();
            Console.WriteLine("  {0,-25} {1,4} {2,4} {3,4} {4,4} {5,5} {6,5} {7,5} {8,4}",
                team.Name,
                team.GamesPlayed, team.Wins, team.Draws, team.Losses,
                team.GoalsScored, team.GoalsConceded, team.GoalDifference, team.Points);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ─── Futbolçular ───────────────────────────────");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,8}  {1,-30}  {2,4}", "Forma №", "Ad Soyad", "Qol");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 50));
            Console.ResetColor();

            foreach (var p in team.Players.OrderBy(p => p.ShirtNumber))
            {
                Console.WriteLine("  {0,8}  {1,-30}  {2,4}",
                    p.ShirtNumber, p.FullName, p.Goals);
            }
            Console.WriteLine();
        }

        // ── Ən çox qol atan / yiyən komandalar ───────────

        public static void PrintTeamGoalTable(IEnumerable<Team> teams, string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  ═══ {title} ═══");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,-25} {1,6} {2,6}", "Komanda", "AQ", "YQ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 40));
            Console.ResetColor();

            foreach (var t in teams)
                Console.WriteLine("  {0,-25} {1,6} {2,6}", t.Name, t.GoalsScored, t.GoalsConceded);

            Console.WriteLine();
        }

        // ── Top qol atanlar ───────────────────────────────

        public static void PrintTopScorers(IEnumerable<Player> players)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ═══ Liqada ən çox qol atan futbolçular ═══");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,-20} {1,8}  {2,-30}  {3,4}",
                "Komanda", "Forma №", "Ad Soyad", "Qol");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 68));
            Console.ResetColor();

            int rank = 1;
            foreach (var p in players)
            {
                Console.ForegroundColor = rank == 1 ? ConsoleColor.Yellow : ConsoleColor.White;
                Console.WriteLine("  {0,-20} {1,8}  {2,-30}  {3,4}",
                    p.Team?.Name ?? "—", p.ShirtNumber, p.FullName, p.Goals);
                Console.ResetColor();
                rank++;
            }
            Console.WriteLine();
        }

        // ── Komanda siyahısı ──────────────────────────────

        public static void PrintTeamList(IEnumerable<Team> teams)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,4}  {1,-25}  {2,4}  {3,-20}",
                "ID", "Komanda", "Kod", "Stadion");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 60));
            Console.ResetColor();

            foreach (var t in teams)
                Console.WriteLine("  {0,4}  {1,-25}  {2,4}  {3,-20}",
                    t.Id, t.Name, t.Code, t.Stadium?.Name ?? "—");
            Console.WriteLine();
        }

        // ── Futbolçu siyahısı ─────────────────────────────

        public static void PrintPlayerList(IEnumerable<Player> players)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,4}  {1,8}  {2,-30}  {3,-20}  {4,4}",
                "ID", "Forma №", "Ad Soyad", "Komanda", "Qol");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 72));
            Console.ResetColor();

            foreach (var p in players)
                Console.WriteLine("  {0,4}  {1,8}  {2,-30}  {3,-20}  {4,4}",
                    p.Id, p.ShirtNumber, p.FullName, p.Team?.Name ?? "—", p.Goals);
            Console.WriteLine();
        }

        // ── Stadion siyahısı ──────────────────────────────

        public static void PrintStadiumList(IEnumerable<Stadium> stadiums)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,4}  {1,-35}  {2,10}", "ID", "Stadion adı", "Tutum");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 55));
            Console.ResetColor();

            foreach (var s in stadiums)
                Console.WriteLine("  {0,4}  {1,-35}  {2,10}", s.Id, s.Name, s.Capacity);
            Console.WriteLine();
        }

        // ── Oyun siyahısı ─────────────────────────────────

        public static void PrintGameList(IEnumerable<Game> games)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  {0,4}  {1,5}  {2,-22}  {3,-5}  {4,-22}",
                "ID", "Həftə", "Ev Sahibi", "Nəticə", "Qonaq");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 65));
            Console.ResetColor();

            foreach (var g in games)
                Console.WriteLine("  {0,4}  {1,5}  {2,-22}  {3,-5}  {4,-22}",
                    g.Id, g.WeekNumber,
                    g.HomeTeam?.Name ?? "—",
                    g.Result,
                    g.AwayTeam?.Name ?? "—");
            Console.WriteLine();
        }
    }

}
