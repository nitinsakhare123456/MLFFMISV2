using DataAndModels.DataModels.Inception;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.Inception;

public class InceptionANPRRepository
{
    public ResultInfo SummaryList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[inception_anpr_data_summary]",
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

    public List<InceptionANPRModel>? List
        (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string cch_class)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[inception_anpr_data_details]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<InceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new InceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                EventDt = row["event_dt"].ToDate(),
                FrontVehNO = row["front_veh_no"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                EventUniqueId = row["event_unique_id"].ToString(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                LaneId = row["lane_id"].ToString(),
                CchClass = row["vehicle_class"].ToString(),
                EventPolicyId = row["event_policy_id"].ToString(),

                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),
                FrontCamPlateImg = row["front_cam_plate_img"].ToString(),
                RearCamPlateImg = row["rear_cam_plate_img"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                FrontOverviewRecording = row["front_overview_recording"].ToString(),
                RearOverviewRecording = row["back_overview_recording"].ToString()
            });
        }
        return list;
    }

    public List<InceptionANPRModel>? Details
        (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type,string lane_id, string cch_class,string veh_no)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[inception_anpr_data_all_details]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "lane_id", Value  = (lane_id!=""?lane_id:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
                new DbParam { Param = "veh_no", Value  = veh_no}
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<InceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new InceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                EventDt = row["event_dt"].ToDate(),
                FrontVehNO = row["front_veh_no"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                EventUniqueId = row["event_unique_id"].ToString(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                LaneId = row["lane_id"].ToString(),
                CchClass = row["vehicle_class"].ToString(),
                EventPolicyId = row["event_policy_id"].ToString(),

                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),
                FrontCamPlateImg = row["front_cam_plate_img"].ToString(),
                RearCamPlateImg = row["rear_cam_plate_img"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                FrontOverviewRecording = row["front_overview_recording"].ToString(),
                RearOverviewRecording = row["back_overview_recording"].ToString()
            });
        }

        return list;
    }


    public ResultInfo AccuracySummary(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_inception_anpr_accuracy_summary]",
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

    public List<InceptionANPRModel>? AccuracySummaryList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string event_policy_id)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_inception_anpr_accuracy_details]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "event_policy_id", Value  = (event_policy_id!=""?event_policy_id:null)},
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<InceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new InceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EntryDt = row["entry_dt"].ToDate(),
                EventDt = row["event_dt"].ToDate(),
                EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                FrontVehNO = row["front_veh_no"].ToString(),
                RearVehNo = row["rear_veh_no"].ToString(),
                CchClass = row["cch_class"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),
                FrontCamPlateImg = row["front_cam_plate_img"].ToString(),
                RearCamPlateImg = row["rear_cam_plate_img"].ToString(),
                EventPolicyId = row["event_policy_id"].ToString(),
                EventPocilyMsg = row["event_policy_msg"].ToString(),
                //ReadingCount = row["reading_count"].ToInt(),
                IsRejected = row["is_rejected"].ToBool(),
                IsReady = row["is_ready"].ToBool(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ImgLocation = row["img_loc"].ToString()
            });
        }

        return list;
    }
}
