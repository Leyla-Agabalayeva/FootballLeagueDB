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
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly ITeamRepository _teamRepository;

        public PlayerService(IPlayerRepository playerRepository, ITeamRepository teamRepository)
        {
            _playerRepository = playerRepository;
            _teamRepository = teamRepository;
        }

        public async Task<IEnumerable<Player>> GetAllPlayersAsync()
            => await _playerRepository.GetAllAsync();

        public async Task<Player?> GetPlayerByIdAsync(int id)
            => await _playerRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Player>> GetPlayersByTeamAsync(int teamId)
            => await _playerRepository.GetByTeamAsync(teamId);

        public async Task<IEnumerable<Player>> GetTopScorersAsync(int count = 10)
            => await _playerRepository.GetTopScorersAsync(count);

        public async Task<Player> CreatePlayerAsync(int shirtNumber, string firstName, string lastName, int teamId)
        {
            if (shirtNumber < 1 || shirtNumber > 99)
                throw new ArgumentException("Forma nömrəsi 1 ilə 99 arasında olmalıdır.");

            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Ad boş ola bilməz.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Soyad boş ola bilməz.");

            if (!await _teamRepository.ExistsAsync(teamId))
                throw new InvalidOperationException($"ID={teamId} olan komanda tapılmadı.");

            if (!await _playerRepository.IsShirtNumberUniqueInTeamAsync(teamId, shirtNumber))
                throw new InvalidOperationException(
                    $"Bu komandada {shirtNumber} nömrəli forma artıq mövcuddur.");

            var player = new Player
            {
                ShirtNumber = shirtNumber,
                Name = firstName.Trim(),
                Surname = lastName.Trim(),
                TeamId = teamId,
                Goals = 0
            };

            await _playerRepository.AddAsync(player);
            return player;
        }

        public async Task UpdatePlayerAsync(int id, int shirtNumber, string firstName, string lastName, int teamId)
        {
            var player = await _playerRepository.GetByIdAsync(id)
                ?? throw new InvalidOperationException($"ID={id} olan futbolçu tapılmadı.");

            if (shirtNumber < 1 || shirtNumber > 99)
                throw new ArgumentException("Forma nömrəsi 1 ilə 99 arasında olmalıdır.");

            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Ad boş ola bilməz.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Soyad boş ola bilməz.");

            if (!await _teamRepository.ExistsAsync(teamId))
                throw new InvalidOperationException($"ID={teamId} olan komanda tapılmadı.");

            if (!await _playerRepository.IsShirtNumberUniqueInTeamAsync(teamId, shirtNumber, id))
                throw new InvalidOperationException(
                    $"Bu komandada {shirtNumber} nömrəli forma artıq mövcuddur.");

            player.ShirtNumber = shirtNumber;
            player.Name = firstName.Trim();
            player.Surname = lastName.Trim();
            player.TeamId = teamId;

            await _playerRepository.UpdateAsync(player);
        }

        public async Task DeletePlayerAsync(int id)
        {
            var player = await _playerRepository.GetByIdAsync(id)
                ?? throw new InvalidOperationException($"ID={id} olan futbolçu tapılmadı.");

            await _playerRepository.DeleteAsync(player);
        }
    }

}
