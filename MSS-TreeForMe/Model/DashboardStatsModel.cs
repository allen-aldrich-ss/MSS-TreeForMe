using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class AdminStat
    {
        public string AdminName { get; set; } = "";
        public int ProcessedCount { get; set; }
    }

    public class VolunteerStat
    {
        public int Rank { get; set; }
        public string VolunteerName { get; set; } = "";
        public int TotalHours { get; set; }
    }

    public class ActivityModel
    {
        public string Description { get; set; } = "";
        public string ActivityColor { get; set; } = "#1C3B22";
    }
}
