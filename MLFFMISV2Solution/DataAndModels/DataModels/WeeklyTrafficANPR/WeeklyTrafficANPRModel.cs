using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.WeeklyTrafficANPR;
    public class WeeklyTrafficANPRModel
    {
        public int TotalCount { get; set; }

        public string? ClassName { get; set; }

        public int ClassId { get; set; }
        public int TotalCountCurrentWeek { get; set; }
        public int TotalCountPreviousWeek { get; set; }
        public int TotalCountPreviousYear { get; set; }
    }
