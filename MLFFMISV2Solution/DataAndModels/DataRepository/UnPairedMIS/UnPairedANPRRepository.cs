using DataAndModels.DataModels.Inception;
using DataAndModels.DataModels.UnPaired;
using NeelabhCoreTools.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataRepository.UnPairedMIS
{
    public class UnPairedANPRRepository
    {
        public List<UnPairedANPRModel>? List(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null,  string? veh_no = null, string? cch_class = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[rept].[sp_upaired_anpr]",
                Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },
                new DbParam { Param = "lane_id", Value  = lane_id },
                new DbParam { Param = "veh_no", Value  = veh_no },
                new DbParam { Param = "cch_class", Value  = cch_class },
            }
            }.ExecuteTable();

            if (rInfo.HasError) return null;
            if (rInfo.Table == null) return null;

            var list = new List<UnPairedANPRModel>();

            foreach (DataRow row in rInfo.Table.Rows)
            {
                list.Add(new UnPairedANPRModel
                {
                    PostincpId = row["postincp_id"].ToLong(),
                    Gantry = row["gantry"].ToString(),
                    InceptionId = row["inception_id"].ToLong(),
                    EntryDt = row["entry_dt"].ToDate(),
                    EventUniqueId = row["event_unique_id"].ToString(),
                    EventDt = row["event_dt"].ToDate(),
                    LaneId = row["lane_id"].ToString(),
                    CchClass = row["vehicle_class"].ToString(),
                    FrontVehNo = row["front_veh_no"].ToString(),
                    FrontCamImg = row["front_cam_img"].ToString(),
                    FrontCamPlateImg = row["front_cam_plate_img"]?.ToString(),
                    RearVehNo = row["rear_veh_no"]?.ToString(),
                    RearCamImg = row["rear_cam_img"].ToString(),
                    RearCamPlateImg = row["rear_cam_plate_img"]?.ToString(),
                    AxleCount = row["axle_count"].ToString(),
                });
            }
            return list;
        }
    }
}
