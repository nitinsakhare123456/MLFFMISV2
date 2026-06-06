using DataAndModels.DataModels.AuditAnpr;
using DataAndModels.DataModels.Inception;
using Microsoft.Extensions.Logging;
using NeelabhCoreTools.SqlClient;
using System.Data;
using static System.Net.WebRequestMethods;

namespace DataAndModels.DataRepository.Audit;

public class AuditReportsRepository
{
    public List<AuditAnprModel>? AuditReportNonTollableList(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_audit_non_tollable_get_list]",
            //SQLAction = "select",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<AuditAnprModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new AuditAnprModel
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
                CchClass = row["vehicle_class"].ToString(),
                AxleCount = row["axle_count"].ToString(),
                FrontCamImg = row["front_cam_img"].ToString(),
                RearCamImg = row["rear_cam_img"].ToString(),
                FrontCamPlateImg = row["front_cam_plate_img"].ToString(),
                RearCamPlateImg = row["rear_cam_plate_img"].ToString(),
                //ReadingCount = row["reading_count"].ToInt(),
                EventPolicyId = row["event_policy_id"].ToString(),
                EventPolicyMsg = row["event_policy_msg"].ToString(),
                RejectReason = row["rejected_reason"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
            });
        }

        return list;
    }

    public DataTable AuditReportANPRSummary(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_audit_anpr_summary]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();
        return resultInfo.Table;
    }

    public List<PostInceptionANPRModel>? AuditReportANPRSummaryDetails(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string anpr_audit_status)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_audit_anpr_details]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "anpr_audit_status", Value  = anpr_audit_status },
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
                EventPocilyMsg = row["event_policy_msg"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                AnprAuditDt = row["audit_dt"].ToDate(),
                AuditStatus = row["audit_state"].ToString(),
                AnprAuditBy = row["audit_by"].ToString(),
                ImgLocation = row["img_loc"].ToString()
            });
        }
        return list;
    }

    public DataTable AuditReportOverViewSummary(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {

        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_overview_summary]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();

        return resultInfo.Table;
    }

    public List<PostInceptionANPRModel>? PlateTemperedReportDetails(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_plate_tempered]",
            SQLAction = "d",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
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
                EventPocilyMsg = row["event_policy_msg"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ReqTagID = row["rtd_tag_id"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                //AnprAuditDt = row["anpr_audit_dt"].ToDate(),
                //AuditStatus = row["anpr_audit_status"].ToString(),
            });
        }

        return list;
    }

    public List<PostInceptionANPRModel>? UVReportDetails(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_uv]",
            //SQLAction = "summary-details",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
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
                EventPocilyMsg = row["event_policy_msg"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                ReqTagID = row["rtd_tag_id"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                AnprAuditDt = row["anpr_audit_dt"].ToDate(),
                AnprAuditBy = row["anpr_audit_by"].ToString(),
            });
        }

        return list;
    }

    public DataTable ENoticeRegistered(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_enotice_registered_list]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();
        return resultInfo.Table;
    }

    public List<PostInceptionANPRModel>? ENoticeUnRegistered(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_enotice_unregistered_list]",
            SQLAction = "u",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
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
                EventPocilyMsg = row["event_policy_msg"].ToString(),
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                AnprAuditDt = row["audit_dt"].ToDate(),
                AuditStatus = row["audit_state"].ToString(),
                AnprAuditBy = row["audit_by"].ToString(),
                TagStatus = row["rtd_tag_status"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
            });
        }

        return list;
    }

    public DataTable PlazaDataSummary(DateTime from_dt, DateTime to_dt, string? gantry = null)
    {

        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[rept].[sp_plaza_data]",
            SQLAction = "summary",
            Parameters = new List<DbParam>
        {
            new DbParam { Param = "from_dt", Value  = from_dt },
            new DbParam { Param = "to_dt", Value  =  to_dt},
            new DbParam { Param = "gantry", Value  = gantry },
        }
        }.ExecuteTable();

        return resultInfo.Table;
    }
    public DataTable PlazaMLFFCompareSummary(DateTime from_dt, DateTime to_dt, string? gantry = null)
    {

        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[rept].[sp_plaza_data]",
            SQLAction = "summary-plaza-mlff-compare",
            Parameters = new List<DbParam>
    {
        new DbParam { Param = "from_dt", Value  = from_dt },
        new DbParam { Param = "to_dt", Value  =  to_dt},
        new DbParam { Param = "gantry", Value  = gantry },
    }
        }.ExecuteTable();

        return resultInfo.Table;
    }
}
