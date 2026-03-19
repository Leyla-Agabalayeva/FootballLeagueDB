using FootballLeague.DAL.Data;
using FootballLeague.DAL.Interfaces.Reposiries;
using FootballLeague.DAL.Interfaces.Services;
using FootballLeague.DAL.Repositories;
using FootballLeague.DAL.Services;
using FootballLeague.UI.Menus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using FootballLeague.Infrastructure.Repositories;
// ← добавьте эту строку




// ── Konsol kodlaması düzgün gösterməк üçün ───────────
Console.OutputEncoding = System.Text.Encoding.UTF8;


var services = new ServiceCollection();

// EF Core – SQLite
services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer("Server=Leyla-Comp;Database=FootballDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"));

// ── Repositories ──────────────────────────────────────
services.AddScoped<IStadiumRepository, StadiumRepository>();
services.AddScoped<ITeamRepository, TeamRepository>();
services.AddScoped<IPlayerRepository, PlayerRepository>();
services.AddScoped<IGameRepository, GameRepository>();

// ── Services ──────────────────────────────────────────
services.AddScoped<IStadiumService, StadiumService>();
services.AddScoped<ITeamService, TeamService>();
services.AddScoped<IPlayerService, PlayerService>();
services.AddScoped<IGameService, GameService>();
services.AddScoped<IReportService, ReportService>();

// ── UI ────────────────────────────────────────────────
services.AddScoped<MainMenu>();

var provider = services.BuildServiceProvider();

// ── Verilənlər bazasını yarat / miqrasiya et ──────────
using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// ── Tətbiqi işə sal ───────────────────────────────────
using (var scope = provider.CreateScope())
{
    var menu = scope.ServiceProvider.GetRequiredService<MainMenu>();
    await menu.RunAsync();
}
