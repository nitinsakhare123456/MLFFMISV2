using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.TrafficCountSummary
{
    public class TrafficCountSummaryRFIDModel
    {
        public int TotalCount { get; set; }

        public string? ClassName { get; set; }

        public int ClassId { get; set; }
    }
}
