# FootballLeagueDB

A **.NET 8 console application** for managing a football (soccer) league: stadiums, teams, players, and games, with automatically calculated league statistics. Built with **Entity Framework Core** and **SQL Server**, following a layered architecture (UI → BLL/DAL). The console menu interface is in Azerbaijani, with Dependency Injection wiring and Docker support.

## Tech Stack

- **.NET 8 / C# console app** (async/await throughout)
- **Entity Framework Core 8** + **SQL Server** — data access, migrations, applied automatically on startup
- **Microsoft.Extensions.DependencyInjection** — service registration and resolution
- **Microsoft.Extensions.Configuration** — configuration file support
- **Docker** — a `Dockerfile` is included for containerized builds/runs

## Architecture

The solution (`FootballLeague.sln`) consists of three projects:

| Project | Purpose |
|---|---|
| `FootballLeague.DAL` | Data Access Layer: entity models (`Stadium`, `Team`, `Player`, `Game`, `GameGoal`), `AppDbContext`, repositories, services, and EF Core migrations |
| `FootballLeague.BLL` | Business Logic Layer project (currently a minimal scaffold; most business logic lives in `FootballLeague.DAL/Services`) |
| `FootballLeague.UI` | Console application entry point — dependency injection setup, database migration on startup, and a menu-driven UI (`Menus/`) |

## Data Model

- **Stadium** — venue (`Name`, `Capacity`), hosts multiple teams
- **Team** — a club (`Name`, `Code`), tracks `Wins`, `Draws`, `Losses`, `GoalsScored`, `GoalsConceded`; computes `GamesPlayed`, `GoalDifference`, and league `Points` (3 per win, 1 per draw)
- **Player** — belongs to a `Team` (`ShirtNumber`, `Name`, `Surname`, `Goals`)
- **Game** — a match between a home and away `Team` for a given `WeekNumber`, with `HomeGoals`/`AwayGoals` and a computed `Result` string
- **GameGoal** — records which player scored how many goals in a given game

## Features (Console Menu)

The app presents a hierarchical text menu with the following sections:

- **Stadiums** — list, add, update, delete
- **Teams** — list, add, update, delete
- **Players** — list all, list by team, add, update, delete
- **Games** — list, add, delete (game results feed into team stats)
- **Reports**
  - League table (standings)
  - Team statistics
  - Top-scoring teams
  - Teams with the most goals conceded
  - Top goal scorers (players)

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB / Express / full edition), or Docker if running the container

## Getting Started

1. **Clone the repository:**

   ```bash
   git clone https://github.com/Leyla-Agabalayeva/FootballLeagueDB.git
   cd FootballLeagueDB
   ```

2. **Configure the database connection.**

   ⚠️ Note: the connection string is currently hardcoded in `FootballLeague.UI/Program.cs` (targeting database `FootballDB`), which differs from the connection string in `FootballLeague.UI/appsetting.json` (targeting `FootBallDB`). Update the `Server=` value — and ideally consolidate to read from `appsetting.json` — before running against your own SQL Server instance:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=FootballDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"
     }
   }
   ```

3. **Run the app** — migrations are applied automatically on startup:

   ```bash
   cd FootballLeague.UI
   dotnet run
   ```

4. **(Optional) Run with Docker:**

   ```bash
   docker build -f FootballLeague.UI/Dockerfile -t footballleague .
   docker run -it footballleague
   ```

5. Use the on-screen numeric menu (in Azerbaijani) to manage stadiums, teams, players, games, and view league reports.

## Project Structure

```
FootballLeagueDB/
├── FootballLeague.DAL/   # Models, AppDbContext, repositories, services, migrations
├── FootballLeague.BLL/   # Business logic project (minimal scaffold)
├── FootballLeague.UI/    # Console app: DI setup, menus, Dockerfile
└── FootballLeague.sln    # Solution file
```

## Author

[Leyla Agabalayeva](https://github.com/Leyla-Agabalayeva)
