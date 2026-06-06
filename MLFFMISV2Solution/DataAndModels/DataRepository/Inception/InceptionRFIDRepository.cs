using DataAndModels.DataModels.Inception;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.Inception;

public class InceptionRFIDRepository
{
    public ResultInfo SummaryList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_inception_rfid_data_summary]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt},
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
            }
        }.ExecuteTable();
        return rInfo;
    }

    public List<InceptionRFIDModel>? Details(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string lane_id, string tag_class, string tag_id)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_inception_rfid_data_all_details]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "tag_class", Value  = (tag_class!=""?tag_class:null)},
                new DbParam { Param = "lane_id", Value  = (lane_id!=""?lane_id:null)},
                 new DbParam { Param = "tag_id", Value  = tag_id}
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<InceptionRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new InceptionRFIDModel
            {
                InceptionId = row["incp_id"].ToLong(),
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



    public List<InceptionRFIDModel>? List(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string tag_class)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_inception_rfid_data_details]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "tag_class", Value  = (tag_class!=""?tag_class:null)},
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<InceptionRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new InceptionRFIDModel
            {
                InceptionId = row["incp_id"].ToLong(),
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

    

    public ResultInfo RFIDReaderComparison(DateTime from_dt, DateTime to_dt, string? gantry = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_inception_rfid_data]",
            SQLAction = "summary",
            Parameters = new List<DbParam>
                {
                  new DbParam { Param = "from_dt", Value  = from_dt},
                  new DbParam { Param = "to_dt", Value  =  to_dt},
                  new DbParam { Param = "gantry", Value  = gantry },
                }
        }.ExecuteDataSet();
        return rInfo;
    }

    public List<InceptionRFIDModel>? RFIDReaderComparisonList(DateTime from_dt, DateTime to_dt, string? gantry = null, string? tag_id = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_inception_rfid_data]",
            SQLAction = "select",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },

            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<InceptionRFIDModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new InceptionRFIDModel
            {
                InceptionId = row["incp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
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
