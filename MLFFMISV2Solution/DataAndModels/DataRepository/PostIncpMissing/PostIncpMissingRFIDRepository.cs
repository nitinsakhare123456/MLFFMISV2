using DataAndModels.DataModels.PostInception;
using DataAndModels.DataModels.PostInceptionMissing;
using DataAndModels.DataModels.PostIncpMissing;
using NeelabhCoreTools.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataRepository.PostIncpMissing;

public class PostIncpMissingRFIDRepository
{
    public List<PostIncpMissingRFIDModel>? List(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null, string? tag_id = null, string? cch_class = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[rept].[sp_postincp_rfid_data_missing_anpr]",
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

        var list = new List<PostIncpMissingRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostIncpMissingRFIDModel
            {
                InceptionId = row["inception_id"].ToLong(),
                PostincpId = row["inception_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                EntryDt = row["entry_dt"].ToDate(),
                EventDt = row["event_dt"].ToDate(),
                EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                TagId = row["tag_id"].ToString(),
                Antenna = row["antenna"].ToString(),
                TagClass = row["tag_class"].ToString(),
                CchClass = row["cch_class"].ToString(),
                //RssiValue = row["rssi_value"].ToString(),
                //ReadingCount = row["reading_count"].ToInt(),
              
            });
        }

        return list;
    }
}
