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
    public class StadiumService : IStadiumService
    {
        private readonly IStadiumRepository _stadiumRepository;

        public StadiumService(IStadiumRepository stadiumRepository)
            => _stadiumRepository = stadiumRepository;

        public async Task<IEnumerable<Stadium>> GetAllStadiumsAsync()
            => await _stadiumRepository.GetAllAsync();

        public async Task<Stadium?> GetStadiumByIdAsync(int id)
            => await _stadiumRepository.GetByIdAsync(id);

        public async Task<Stadium> CreateStadiumAsync(string name, int capacity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Stadion adı boş ola bilməz.");

            if (name.Length > 100)
                throw new ArgumentException("Stadion adı maksimum 100 simvol ola bilər.");

            if (capacity <= 0)
                throw new ArgumentException("Tutum müsbət ədəd olmalıdır.");

            var stadium = new Stadium { Name = name.Trim(), Capacity = capacity };
            await _stadiumRepository.AddAsync(stadium);
            return stadium;
        }

        public async Task UpdateStadiumAsync(int id, string name, int capacity)
        {
            var stadium = await _stadiumRepository.GetByIdAsync(id)
                ?? throw new InvalidOperationException($"ID={id} olan stadion tapılmadı.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Stadion adı boş ola bilməz.");

            if (name.Length > 100)
                throw new ArgumentException("Stadion adı maksimum 100 simvol ola bilər.");

            if (capacity <= 0)
                throw new ArgumentException("Tutum müsbət ədəd olmalıdır.");

            stadium.Name = name.Trim();
            stadium.Capacity = capacity;
            await _stadiumRepository.UpdateAsync(stadium);
        }

        public async Task DeleteStadiumAsync(int id)
        {
            var stadium = await _stadiumRepository.GetByIdAsync(id)
                ?? throw new InvalidOperationException($"ID={id} olan stadion tapılmadı.");

            await _stadiumRepository.DeleteAsync(stadium);
        }
    }

}
