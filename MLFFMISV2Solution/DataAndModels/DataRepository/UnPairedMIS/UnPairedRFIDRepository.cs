using DataAndModels.DataModels.PostInception;
using DataAndModels.DataModels.UnPaired;
using NeelabhCoreTools.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataRepository.UnPairedRFID
{
    public class UnPairedRFIDRepository
    {
        public List<UnPairedRFIDModel>? List(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null, string? tag_id = null, string? cch_class = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[rept].[sp_upaired_rfid]",
                Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },
                new DbParam { Param = "lane_id", Value  = lane_id },
                new DbParam { Param = "tag_id", Value  = tag_id },
                new DbParam { Param = "cch_class", Value  = cch_class },
            }
            }.ExecuteTable();

            if (rInfo.HasError) return null;
            if (rInfo.Table == null) return null;

            var list = new List<UnPairedRFIDModel>();

            foreach (DataRow row in rInfo.Table.Rows)
            {
                list.Add(new UnPairedRFIDModel
                {
                    PostincpId = row["postincp_id"].ToLong(),
                    Gantry = row["gantry"].ToString(),
                    InceptionId = row["inception_id"].ToLong(),
                    EntryDt = row["entry_dt"].ToDate(),
                    EventUniqueId = row["event_unique_id"].ToString(),
                    EventDt = row["event_dt"].ToDate(),
                    LaneId = row["lane_id"].ToString(),
                    TagId = row["tag_id"].ToString(),
                    Antenna = row["antenna"].ToString(),
                    TagClass = row["tag_class"].ToString(),
                    CchClass = row["cch_class"].ToString(),
                    ReqtagVehNo = row["reqtag_veh_no"]?.ToString(),
                });
            }

            return list;
        }
    }
}
