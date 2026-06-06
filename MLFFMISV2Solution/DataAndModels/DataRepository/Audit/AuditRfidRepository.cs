using DataAndModels.DataModels.PairedData;
using DataAndModels.DataModels.PostInception;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.Audit
{
    public class AuditRfidRepository
    {
        public List<PostInceptionRFIDModel>? List
            (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string? tag_status = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[n_postincp].[audit_rfid_select]",
                SQLAction = "s",
                Parameters = new List<DbParam>
                {
                    new DbParam { Param = "from_dt", Value  = from_dt },
                    new DbParam { Param = "to_dt", Value  = to_dt },
                    new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                    new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                    new DbParam { Param = "tag_status", Value  = tag_status },
                }
            }.ExecuteTable();

            if (rInfo.HasError) return null;
            if (rInfo.Table == null) return null;

            var list = new List<PostInceptionRFIDModel>();

            foreach (DataRow row in rInfo.Table.Rows)
            {
                list.Add(new PostInceptionRFIDModel
                {
                    PostInceptionId = row["postincp_id"].ToLong(),
                    Gantry = row["gantry"].ToString(),
                    GantryName = row["gantry_nm"].ToString(),
                    //EntryDt = row["entry_dt"].ToDate(),
                    EventDt = row["event_dt"].ToDate(),
                    EventUniqueId = row["event_unique_id"].ToString(),
                    LaneId = row["lane_id"].ToString(),
                    TagId = row["tag_id"].ToString(),
                    ReqTagVehNo = row["rtd_veh_no"].ToString(),
                    TagClass = row["tag_class"].ToString(),
                    CchClass = row["cch_class"].ToString(),
                    TagStatus = row["rtd_tag_status"].ToString(),
                });
            }
            return list;
        }

        public PostInceptionRFIDModel? GetDetails(long? PostInceptionId = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[n_postincp].[audit_rfid_details]",
                SQLAction = "d",
                Parameters = new List<DbParam> {
                    new DbParam { Param = "postincp_id", Value = PostInceptionId },
                }
            }.ExecuteTable();

            if (rInfo.HasError) return null;
            PostInceptionRFIDModel model = null;

            if (rInfo.Table != null && rInfo.Table.Rows.Count == 1)
            {
                var row = rInfo.Table.Rows[0];
                model = new PostInceptionRFIDModel
                {
                    PostInceptionId = row["postincp_id"].ToLong(),
                    Gantry = row["gantry"].ToString(),
                    GantryName = row["gantry_nm"].ToString(),
                    //EntryDt = row["entry_dt"].ToDate(),
                    EventDt = row["event_dt"].ToDate(),
                    EventUniqueId = row["event_unique_id"].ToString(),
                    LaneId = row["lane_id"].ToString(),
                    TagId = row["tag_id"].ToString(),
                    ReqTagVehNo = row["rtd_veh_no"].ToString(),
                    TagClass = row["tag_class"].ToString(),
                    CchClass = row["cch_class"].ToString(),
                    TagStatus = row["rtd_tag_status"].ToString()
                };
            }
            return model;
        }

        public ResultInfo UpdateRFID(PairRfidModel model)
        {
            return new DbTools(Info.DbConnection)
            {
                Command = "[n_postincp].[audit_rfid_update]",
                SQLAction = "u",
                Parameters = new List<DbParam> {
                    new DbParam { Param = "postincp_id", Value = model.PostIncpId },
                    new DbParam { Param = "front_img", Value = "path:"+model.FrontCamImg },
                    new DbParam { Param = "back_img", Value = "path:"+model.BackCamImg },
                    new DbParam { Param = "class", Value = model.VehicleClass },
                    new DbParam { Param = "audit_by", Value = model.AuditBy },
                    new DbParam { Param = "veh_no", Value = model.VehicleNo },
                    //new DbParam { Param = "axle_count", Value = model.AxleCount },
                }
            }.Execute();
        }
    }
}
