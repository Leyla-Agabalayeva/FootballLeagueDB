using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.DAL.Entities
{
    public class Player
    {
        public int Id { get; set; }
        public int ShirtNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public int Goals { get; set; } = 0;
        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;
        public ICollection<GameGoal> GameGoals { get; set; } = new List<GameGoal>();

        public string FullName => $"{Name} {Surname}";
    }
}
