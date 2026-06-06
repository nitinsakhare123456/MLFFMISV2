using DataAndModels.DataModels.Inception;
using DataAndModels.DataModels.PostInceptionMissing;
using NeelabhCoreTools.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataRepository.PostIncpMissing;

public class PostIncpMissingANPRRepository
{
    public List<PostIncpMissingANPRModel>? List(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null, string? veh_no = null, string? cch_class = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[rept].[sp_postincp_anpr_data_missing_rfid]",
            Parameters = new List<DbParam>
        {
            new DbParam { Param = "fromDate", Value  = from_dt },
            new DbParam { Param = "toDate", Value  =  to_dt},
            new DbParam { Param = "Gantry", Value  = gantry },
            new DbParam { Param = "lane_id", Value  = lane_id },
            new DbParam { Param = "veh_no", Value  = veh_no },
            new DbParam { Param = "cch_class", Value  = cch_class },
          
        }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostIncpMissingANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostIncpMissingANPRModel
            {
                InceptionId = row["inception_id"].ToLong(),
                PostincpId = row["inception_id"].ToLong(),
                
                //Gantry = row["gantry"].ToString(),
                //EntryDt = row["entry_dt"].ToDate(),
                EventDt = row["event_dt"].ToDate(),
                EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                FrontVehNO = row["front_veh_no"].ToString(),
                RearVehNo = row["rear_veh_no"].ToString(),
                //CchClass = row["cch_class"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),

              
            });
        }

        return list;
    }
}
