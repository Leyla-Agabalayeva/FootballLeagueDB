using FootballLeague.DAL.Entities;
using FootballLeague.DAL.Interfaces.Reposiries;
using FootballLeague.DAL.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.DAL.Services
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IStadiumRepository _stadiumRepository;

        public TeamService(ITeamRepository teamRepository, IStadiumRepository stadiumRepository)
        {
            _teamRepository = teamRepository;
            _stadiumRepository = stadiumRepository;
        }
        public async Task<IEnumerable<Team>> GetAllTeamsAsync()
            => await _teamRepository.GetAllWithStadiumAsync();

        public async Task<Team?> GetTeamByIdAsync(int id)
            => await _teamRepository.GetByIdAsync(id);

        public async Task<Team?> GetTeamWithPlayersAsync(int id)
            => await _teamRepository.GetWithPlayersAsync(id);

        public async Task<Team> CreateTeamAsync(string name, int code, int stadiumId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Komanda adı boş ola bilməz.");

            if (code < 1 || code > 99)
                throw new ArgumentException("Komanda kodu 1 ilə 99 arasında olmalıdır.");

            if (!await _teamRepository.IsNameUniqueAsync(name))
                throw new InvalidOperationException($"'{name}' adlı komanda artıq mövcuddur.");

            if (!await _teamRepository.IsCodeUniqueAsync(code))
                throw new InvalidOperationException($"'{code}' kodlu komanda artıq mövcuddur.");

            if (!await _stadiumRepository.ExistsAsync(stadiumId))
                throw new InvalidOperationException($"ID={stadiumId} olan stadion tapılmadı.");

            var team = new Team
            {
                Name = name.Trim(),
                Code = code,
                StadiumId = stadiumId,
                Wins = 0,
                Draws = 0,
                Losses = 0,
                GoalsScored = 0,
                GoalsConceded = 0
            };

            await _teamRepository.AddAsync(team);
            return team;
        }
        public async Task UpdateTeamAsync(int id, string name, int code, int stadiumId)
        {
            var team = await _teamRepository.GetByIdAsync(id)
                ?? throw new InvalidOperationException($"ID={id} olan komanda tapılmadı.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Komanda adı boş ola bilməz.");

            if (code < 1 || code > 99)
                throw new ArgumentException("Komanda kodu 1 ilə 99 arasında olmalıdır.");

            if (!await _teamRepository.IsNameUniqueAsync(name, id))
                throw new InvalidOperationException($"'{name}' adlı komanda artıq mövcuddur.");

            if (!await _teamRepository.IsCodeUniqueAsync(code, id))
                throw new InvalidOperationException($"'{code}' kodlu komanda artıq mövcuddur.");

            if (!await _stadiumRepository.ExistsAsync(stadiumId))
                throw new InvalidOperationException($"ID={stadiumId} olan stadion tapılmadı.");

            team.Name = name.Trim();
            team.Code = code;
            team.StadiumId = stadiumId;

            await _teamRepository.UpdateAsync(team);
        }
        public async Task DeleteTeamAsync(int id)
        {
            var team = await _teamRepository.GetByIdAsync(id)
                ?? throw new InvalidOperationException($"ID={id} olan komanda tapılmadı.");

            await _teamRepository.DeleteAsync(team);
        }
    }

}
