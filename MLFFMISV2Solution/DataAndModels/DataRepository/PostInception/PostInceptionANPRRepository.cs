using DataAndModels.DataModels.Inception;
using Microsoft.Extensions.Logging;
using NeelabhCoreTools.SqlClient;
using System.Data;
using static System.Net.WebRequestMethods;

namespace DataAndModels.DataRepository.Inception;

public class PostInceptionANPRRepository
{
    public ResultInfo SummaryList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_anpr_data_summary]",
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

    public List<PostInceptionANPRModel>? Details(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string cch_class)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_anpr_data_details]",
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

        var list = new List<PostInceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EntryDt = row["entry_dt"].ToDate(),
                EventDt = row["event_dt"].ToDate(),
                //EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                FrontVehNO = row["front_veh_no"].ToString(),
                RearVehNo = row["rear_veh_no"].ToString(),
                CchClass = row["cch_class"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),
                FrontCamPlateImg = row["front_cam_plate_img"].ToString(),
                RearCamPlateImg = row["rear_cam_plate_img"].ToString(),
                //ReadingCount = row["reading_count"].ToInt(),
                IsRejected = row["is_rejected"].ToBool(),
                IsReady = row["is_ready"].ToBool(),
                EventPolicyId = row["event_policy_id"].ToString(),
                EventPocilyMsg = row["event_policy_msg"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                FrontOverviewRecording = row["front_overview_recording"].ToString(),
                RearOverviewRecording = row["back_overview_recording"].ToString()
            });
        }

        return list;
    }

    public List<PostInceptionANPRModel>? AnprList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string cch_class, string lane_id, string veh_no)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_anpr_data_anpr_details]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
                new DbParam { Param = "lane_id", Value  = (lane_id!=""?lane_id:null)},
                new DbParam { Param = "veh_no", Value  = (veh_no!=""?veh_no:null)}
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EntryDt = row["entry_dt"].ToDate(),
                EventDt = row["event_dt"].ToDate(),
                //EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                FrontVehNO = row["front_veh_no"].ToString(),
                RearVehNo = row["rear_veh_no"].ToString(),
                CchClass = row["cch_class"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),
                FrontCamPlateImg = row["front_cam_plate_img"].ToString(),
                RearCamPlateImg = row["rear_cam_plate_img"].ToString(),
                //ReadingCount = row["reading_count"].ToInt(),
                IsRejected = row["is_rejected"].ToBool(),
                IsReady = row["is_ready"].ToBool(),
                EventPolicyId = row["event_policy_id"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                FrontOverviewRecording = row["front_overview_recording"].ToString(),
                RearOverviewRecording = row["back_overview_recording"].ToString()
            });
        }
        return list;

    }

    public List<PostInceptionANPRModel>? AccuracyList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string cch_class, string lane_id, string veh_no, string event_policy_id)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_anpr_data_anpr_accuracy]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
                new DbParam { Param = "lane_id", Value  = (lane_id!=""?lane_id:null)},
                new DbParam { Param = "veh_no", Value  = veh_no},
                new DbParam { Param = "event_policy_id", Value  = (event_policy_id!=""?event_policy_id:null)}
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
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
                ImgLocation = row["img_loc"].ToString(),
                FrontOverviewRecording = row["front_overview_recording"].ToString(),
                RearOverviewRecording = row["back_overview_recording"].ToString()
            });
        }

        return list;
    }

    public List<PostInceptionANPRModel>? NonMergeANPRList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type,
        string cch_class, string lane_id, string veh_no)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_anpr_non_merge_details]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "lane_id", Value  = (lane_id!=""?lane_id:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
                new DbParam { Param = "veh_no", Value  = veh_no },
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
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
                //ReadingCount = row["reading_count"].ToInt(),
                EventPolicyId = row["event_policy_id"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
            });
        }
        return list;
    }





    public List<PostInceptionANPRModel>? List1(DateTime from_dt, DateTime to_dt, string gantry, string? cch_class = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_postincp_anpr_data]",
            SQLAction = "select",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },
                //new DbParam { Param = "lane_id", Value  = lane_id },
                //new DbParam { Param = "veh_no", Value  = veh_no },
                new DbParam { Param = "cch_class", Value  = cch_class },
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionANPRModel
            {
                InceptionId = row["incp_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                GantryName = row["gantry_nm"].ToString(),
                EntryDt = row["entry_dt"].ToDate(),
                EventDt = row["event_dt"].ToDate(),
                //EventUniqueId = row["event_unique_id"].ToString(),
                LaneId = row["lane_id"].ToString(),
                FrontVehNO = row["front_veh_no"].ToString(),
                RearVehNo = row["rear_veh_no"].ToString(),
                CchClass = row["cch_class"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),
                FrontCamPlateImg = row["front_cam_plate_img"].ToString(),
                RearCamPlateImg = row["rear_cam_plate_img"].ToString(),
                //ReadingCount = row["reading_count"].ToInt(),
                IsRejected = row["is_rejected"].ToBool(),
                IsReady = row["is_ready"].ToBool(),
                EventPolicyId = row["event_policy_id"].ToString(),
                EventPocilyMsg = row["event_policy_msg"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
            });
        }

        return list;
    }
}
