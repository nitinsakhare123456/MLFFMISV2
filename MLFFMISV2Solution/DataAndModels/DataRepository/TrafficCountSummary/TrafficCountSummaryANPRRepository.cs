using DataAndModels.DataModels.PairedData;
using DataAndModels.DataModels.TrafficCountSummary;
using NeelabhCoreTools.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataRepository.TrafficCountSummary
{
    public class TrafficCountSummaryANPRRepository
    {
        public ResultInfo List(DateTime from_dt, DateTime to_dt, string? lane_id = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[dbo].[sp_report_traffic_count_summary_anpr]",
                Parameters = new List<DbParam>
                {
                  new DbParam { Param = "from_dt", Value  = from_dt},
                  new DbParam { Param = "to_dt", Value  =  to_dt},
                  new DbParam { Param = "lane_id", Value  = lane_id },
                }
            }.ExecuteDataSet();

            //if (rInfo.HasError) return null;
            //if (rInfo.Table == null) return null;

            //var list = new List<TrafficCountSummaryANPRModel>();

            //foreach (DataRow row in rInfo.Table.Rows)
            //{
            //    list.Add(new TrafficCountSummaryANPRModel
            //    {
            //        ClassId = row["class_id"].ToInt(),
            //        ClassName = row["class_nm"]?.ToString(),
            //        TotalCount = row["total_count"].ToInt(),
            //    });
            //}

            return rInfo;
        }
    }
}
