using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballLeague.DAL.Entities
{
    public class Game
    {
        public int Id { get; set; }
        public int WeekNumber { get; set; }
        public int HomeTeamId { get; set; }
        public Team HomeTeam { get; set; } = null!;
        public int AwayTeamId { get; set; }
        public Team AwayTeam { get; set; } = null!;
        public int HomeGoals { get; set; }
        public int AwayGoals { get; set; }
        public ICollection<GameGoal> Goals { get; set; } = new List<GameGoal>();
        public string Result => $"{HomeGoals}:{AwayGoals}";
    }

}
