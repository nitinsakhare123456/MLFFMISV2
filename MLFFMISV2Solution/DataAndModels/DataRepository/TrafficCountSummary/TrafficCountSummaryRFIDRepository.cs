using NeelabhCoreTools.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataRepository.TrafficCountSummary
{
    public class TrafficCountSummaryRFIDRepository
    {
        public ResultInfo List(DateTime from_dt, DateTime to_dt, string? lane_id = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[dbo].[sp_report_traffic_count_summary_rfid]",
                Parameters = new List<DbParam>
                {
                  new DbParam { Param = "from_dt", Value  = from_dt},
                  new DbParam { Param = "to_dt", Value  =  to_dt},
                  new DbParam { Param = "lane_id", Value  = lane_id },
                }
            }.ExecuteDataSet();

            return rInfo;
        }
    }
}
