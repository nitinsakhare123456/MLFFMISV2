using NeelabhCoreTools.SqlClient;
using System;


namespace DataAndModels.DataRepository.HourlyTrafficRFID
{
    public class HourlyTrafficRFIDRepository
    {
        public ResultInfo List(DateTime from_dt, DateTime to_dt, string? lane_id = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[dbo].[sp_report_hourly_traffic_rfid]",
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
