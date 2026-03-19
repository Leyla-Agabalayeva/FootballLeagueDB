using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.UI.Helpers
{
    public static class ConsoleHelper
    {
        // ── Rəngli çap metodları ──────────────────────────

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✓ {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✗ Xəta: {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"   {message}");
            Console.ResetColor();
        }

        public static void PrintTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"   {title} ");
            Console.ResetColor();
        }

        public static void PrintSeparator()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', 60));
            Console.ResetColor();
        }

        // ── Giriş metodları ───────────────────────────────

        /// <summary>Boş olmayan string oxuyur</summary>
        public static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write($"  {prompt}: ");
                var input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                PrintError("Bu sahə boş ola bilməz. Yenidən daxil edin.");
            }
        }

        /// <summary>Tam ədəd oxuyur (diapazon yoxlaması ilə)</summary>
        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write($"  {prompt}: ");
                var input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;
                PrintError($"Zəhmət olmasa {min}–{max} arasında tam ədəd daxil edin.");
            }
        }

        /// <summary>Bəli/Xeyr sualı</summary>
        public static bool ReadYesNo(string prompt)
        {
            Console.Write($"  {prompt} (b/x): ");
            var input = Console.ReadLine()?.Trim().ToLower();
            return input == "b" || input == "bəli" || input == "yes" || input == "y";
        }

        /// <summary>Davam etmək üçün enter gözləyir</summary>
        public static void WaitForEnter()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  Davam etmək üçün Enter basın...");
            Console.ResetColor();
            Console.ReadLine();
        }

        /// <summary>Menyunu göstərir və seçim qaytarır</summary>
        public static int ShowMenu(string title, string[] options)
        {
            while (true)
            {
                PrintTitle(title);
                for (int i = 0; i < options.Length; i++)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"  [{i + 1}] ");
                    Console.ResetColor();
                    Console.WriteLine(options[i]);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"  [0] ");
                Console.ResetColor();
                Console.WriteLine("Geri");
                Console.WriteLine();

                int choice = ReadInt("Seçiminiz", 0, options.Length);
                return choice;
            }
        }
    }

    /// <summary>char extension metodu</summary>
    file static class CharExtensions
    {
        public static string Repeat(this char c, int count)
            => new string(c, count);
    }

}
