using DataAndModels.DataModels.PostInception;
using Microsoft.Extensions.Logging;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.PostInception;

public class PostInceptionRFIDRepository
{
    public ResultInfo SummaryList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type,
        string tag_reg_status, string tag_status, string is_blacklist)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_rfid_data_summary]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt},
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "tag_reg_status", Value  = (tag_reg_status!=""?tag_reg_status:null)},
                new DbParam { Param = "tag_status", Value  = (tag_status!=""?tag_status:null)},
                new DbParam { Param = "is_blacklist", Value  = (is_blacklist!=""?is_blacklist:null)},
            }
        }.ExecuteTable();
        return rInfo;
    }

    public List<PostInceptionRFIDModel>? List
        (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string tag_class,
        string tag_reg_status, string tag_status, string is_blacklist)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_rfid_data_details]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                 new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "tag_reg_status", Value  = (tag_reg_status!=""?tag_reg_status:null)},
                new DbParam { Param = "tag_status", Value  = (tag_status!=""?tag_status:null)},
                new DbParam { Param = "is_blacklist", Value  = (is_blacklist!=""?is_blacklist:null)},
                new DbParam { Param = "tag_class", Value  = (tag_class!=""?tag_class:null)},
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionRFIDModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EventDt = row["event_dt"].ToDate(),
                EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                TagId = row["tag_id"].ToString(),
                TagClass = row["tag_class"].ToString(),
                CchClass = row["cch_class"].ToString(),
                ReqTagVehNo = row["rtd_veh_no"].ToString(),
                TagStatus = row["rtd_tag_status"].ToString(),
                IsBlacklist = row["reqtag_isblacklist"].ToNBool(),
            });
        }
        return list;
    }

    public List<PostInceptionRFIDModel>? RfidList
        (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string tag_id, string veh_no, string cch_class)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_rfid_data_all_details]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "tag_id", Value  = (tag_id!=""?tag_id:null)},
                new DbParam { Param = "veh_no", Value  = (veh_no!=""?veh_no:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionRFIDModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EventDt = row["event_dt"].ToDate(),
                EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                TagId = row["tag_id"].ToString(),
                TagClass = row["tag_class"].ToString(),
                CchClass = row["cch_class"].ToString(),
                ReqTagVehNo = row["rtd_veh_no"].ToString(),
                TagStatus = row["rtd_tag_status"].ToString(),
                IsBlacklist = row["reqtag_isblacklist"].ToNBool(),
            });
        }
        return list;

    }

    public List<PostInceptionRFIDModel>? RFIDNotProcessedList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type,
       string tag_reg_status, string tag_status, string is_blacklist)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_rfid_data_not_process]",
            SQLAction = "p",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt},
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "tag_reg_status", Value  = (tag_reg_status!=""?tag_reg_status:null)},
                new DbParam { Param = "tag_status", Value  = (tag_status!=""?tag_status:null)},
                new DbParam { Param = "is_blacklist", Value  = (is_blacklist!=""?is_blacklist:null)}
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionRFIDModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EventDt = row["event_dt"].ToDate(),
                EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                TagId = row["tag_id"].ToString(),
                TagClass = row["tag_class"].ToString(),
                CchClass = row["cch_class"].ToString(),
                ReqTagVehNo = row["rtd_veh_no"].ToString(),
                TagStatus = row["rtd_tag_status"].ToString(),
                IsBlacklist = row["reqtag_isblacklist"].ToNBool(),
            });
        }
        return list;
    }


    public List<PostInceptionRFIDModel>? ActualRFIDList(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null, string? tag_id = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_actualrfid_data]",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },
                new DbParam { Param = "lane_id", Value  = lane_id },
                new DbParam { Param = "tag_id", Value  = tag_id },
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionRFIDModel
            {
               
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EntryDt = row["entry_dt"].ToDate(),
                EventDt = row["event_dt"].ToDate(),
                EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                TagId = row["tag_id"].ToString(),
                Antenna = row["antenna"].ToString(),
                TagClass = row["tag_class"].ToString(),
                CchClass = row["cch_class"].ToString(),
                RssiValue = row["rssi_value"].ToString(),
                ReadingCount = row["reading_count"].ToInt(),
                IsRejected = row["is_rejected"].ToBool(),
                IsReady = row["is_ready"].ToBool(),
            });
        }

        return list;
    }
}

