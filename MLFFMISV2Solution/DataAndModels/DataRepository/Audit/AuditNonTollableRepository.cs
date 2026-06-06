using DataAndModels.DataModels.AuditAnpr;
using DataAndModels.DataModels.Inception;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.Audit;

public class AuditNonTollableRepository
{
    public List<AuditAnprModel>? AuditNonTollableList(DateTime from_dt, DateTime to_dt, string? gantry = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[incp].[audit_non_tollable_list]",
            //SQLAction = "select",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<AuditAnprModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new AuditAnprModel
            {
                InceptionId = row["inception_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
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
                IsRejected = row["is_rejected"].ToBool(),
                IsReady = row["is_ready"].ToBool(),
                EventPolicyId = row["event_policy_id"].ToString(),
                EventPolicyMsg = row["event_policy_msg"].ToString(),
            });
        }

        return list;
    }

    public AuditAnprModel? AuditNonTollableGet(string inception_id, string gantry)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[incp].[audit_non_tollable_get]",
            //SQLAction = "select",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "inception_id", Value  =  inception_id},
                new DbParam { Param = "gantry", Value  = gantry },
            }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        AuditAnprModel model = null;

        foreach (DataRow row in rInfo.Table.Rows)
        {
            model = new AuditAnprModel
            {
                InceptionId = row["inception_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
                //EntryDt = row["entry_dt"].ToDate(),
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
                //IsRejected = row["is_rejected"].ToBool(),
                //IsReady = row["is_ready"].ToBool(),
                //EventPolicyId = row["event_policy_id"].ToString(),
                EventPolicyMsg = row["event_policy_msg"].ToString(),
            };
        }

        return model;
    }

    public ResultInfo AuditNonTollableTxn(string InceptionId, string Gantry, string RejectReason)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[incp].[audit_non_tollable_reject]",
            Parameters = new List<DbParam>
                {
                   new  DbParam { Param = "inception_id" , Value = InceptionId},
                   new  DbParam { Param = "gantry" , Value = Gantry},
                   new  DbParam { Param = "rejected_reason" , Value = RejectReason},
                }
        }.Execute();
    }
    public ResultInfo AuditNonTollableEditClass(AuditAnprModel model)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[incp].[audit_non_tollable_edit_class]",
            Parameters = new List<DbParam>
                {
                   new  DbParam { Param = "inception_id" , Value = model.InceptionId},
                   new  DbParam { Param = "gantry" , Value = model.Gantry},
                   new  DbParam { Param = "class" , Value = model.CchClass},
                   new  DbParam { Param = "vrn" , Value = model.NewVehNo},
                   new  DbParam { Param = "axle_count" , Value = model.AxleCount},
                }
        }.Execute();
    }

}
