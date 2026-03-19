using FootballLeague.DAL.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballLeague.UI.Helpers;

namespace FootballLeague.UI.Menus
{
    public class StadiumMenu
    {
        private readonly IStadiumService _stadiumService;

        public StadiumMenu(IStadiumService stadiumService)
            => _stadiumService = stadiumService;

        public async Task ShowAsync()
        {
            while (true)
            {
                int choice = ConsoleHelper.ShowMenu("STADİON İDARƏETMƏSİ", new[]
                {
                "Bütün stadionları göstər",
                "Stadion əlavə et",
                "Stadion yenilə",
                "Stadion sil"
            });

                if (choice == 0) break;

                switch (choice)
                {
                    case 1: await ListStadiumsAsync(); break;
                    case 2: await AddStadiumAsync(); break;
                    case 3: await UpdateStadiumAsync(); break;
                    case 4: await DeleteStadiumAsync(); break;
                }
            }
        }

        // ── Siyahı ────────────────────────────────────────

        private async Task ListStadiumsAsync()
        {
            var stadiums = await _stadiumService.GetAllStadiumsAsync();
            if (!stadiums.Any())
            {
                ConsoleHelper.PrintInfo("Heç bir stadion tapılmadı.");
            }
            else
            {
                TablePrinter.PrintStadiumList(stadiums);
            }
            ConsoleHelper.WaitForEnter();
        }

        // ── Əlavə ─────────────────────────────────────────

        private async Task AddStadiumAsync()
        {
            ConsoleHelper.PrintTitle("YENİ STADİON");
            try
            {
                string name = ConsoleHelper.ReadRequiredString("Stadion adı (maks. 100 simvol)");
                int capacity = ConsoleHelper.ReadInt("Tutum (nəfər)", 1);

                var stadium = await _stadiumService.CreateStadiumAsync(name, capacity);
                ConsoleHelper.PrintSuccess($"Stadion əlavə edildi → ID: {stadium.Id}, Ad: {stadium.Name}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }

        // ── Yeniləmə ──────────────────────────────────────

        private async Task UpdateStadiumAsync()
        {
            ConsoleHelper.PrintTitle("STADİON YENİLƏ");
            await ListStadiumsAsync();
            try
            {
                int id = ConsoleHelper.ReadInt("Yeniləmək istədiyiniz stadionun ID-si", 1);
                var stadium = await _stadiumService.GetStadiumByIdAsync(id);
                if (stadium == null)
                {
                    ConsoleHelper.PrintError($"ID={id} olan stadion tapılmadı.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                ConsoleHelper.PrintInfo($"Mövcud ad: {stadium.Name}  |  Tutum: {stadium.Capacity}");
                string name = ConsoleHelper.ReadRequiredString("Yeni ad");
                int capacity = ConsoleHelper.ReadInt("Yeni tutum", 1);

                await _stadiumService.UpdateStadiumAsync(id, name, capacity);
                ConsoleHelper.PrintSuccess("Stadion uğurla yeniləndi.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.WaitForEnter();
        }

        // ── Silmə ─────────────────────────────────────────

        private async Task DeleteStadiumAsync()
        {
            ConsoleHelper.PrintTitle("STADİON SİL");
            await ListStadiumsAsync();
            try
            {
                int id = ConsoleHelper.ReadInt("Silmək istədiyiniz stadionun ID-si", 1);
                var stadium = await _stadiumService.GetStadiumByIdAsync(id);
                if (stadium == null)
                {
                    ConsoleHelper.PrintError($"ID={id} olan stadion tapılmadı.");
                    ConsoleHelper.WaitForEnter();
                    return;
                }

                ConsoleHelper.PrintInfo($"Silinəcək: {stadium.Name}");
                if (ConsoleHelper.ReadYesNo("Əminsiniz?"))
                {
                    await _stadiumService.DeleteStadiumAsync(id);
                    ConsoleHelper.PrintSuccess("Stadion silindi.");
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
