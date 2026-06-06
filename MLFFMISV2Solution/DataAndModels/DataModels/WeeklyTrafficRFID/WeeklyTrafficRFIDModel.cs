using System;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.WeeklyTrafficRFID;
    public class WeeklyTrafficRFIDModel
{
        

        public string? ClassName { get; set; }

        public int ClassId { get; set; }
        public int TotalCountCurrentWeek { get; set; }
        public int TotalCountPreviousWeek { get; set; }
        public int TotalCountPreviousYear { get; set; }
    }
