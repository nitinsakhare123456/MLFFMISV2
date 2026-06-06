using DataAndModels.DataModels.AuditAnpr;
using DataAndModels.DataModels.Inception;
using DataAndModels.DataModels.Inception.VM;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.AuditAnpr;

public class AuditAnprRepository
{
    public List<PostInceptionANPRModel>? AuditANPRNonTollableList
        (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string? cch_class=null, string? veh_no = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_select_non_toll]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  = to_dt },
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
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
                AuditVehNo = row["front_veh_no"].ToString(),
                AuditVehClass = row["cch_class"].ToString(),
                AuditAxleCount = row["axle_count"].ToString(),
                IsAllowedEdit = row["allowed_edit"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                IsPlateTempered = row["is_plate_tempered"].ToBool(),
                VehClass = row["veh_class"].ToString(),
                TotalCount = row["tot_count"].ToString()
            });
        }

        return list;
    }

    public ResultInfo AuditANPRMarkNonTollable(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_mark_non_toll]",
            SQLAction = "n",
            Parameters = new List<DbParam>
            {
                new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                new  DbParam { Param = "audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }
    public ResultInfo AuditANPR_MarkPT(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_mark_pt]",
            SQLAction = "do",
            Parameters = new List<DbParam>
            {
                new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                new  DbParam { Param = "audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }
    public ResultInfo AuditANPR_UndoMarkPT(string PostInceptionId,string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_mark_pt]",
            SQLAction = "undo",
            Parameters = new List<DbParam>
            {
                new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                new  DbParam { Param = "audit_by" , Value = anpr_audit_by}
            }
        }.Execute();
    }
    public ResultInfo AuditANPRMarkFake(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_mark_fake]",
            SQLAction = "f",
            Parameters = new List<DbParam>
            {
                new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                new  DbParam { Param = "audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }
    public ResultInfo AuditANPRMarkUV(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_mark_uv]",
            SQLAction = "f",
            Parameters = new List<DbParam>
            {
                new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                new  DbParam { Param = "audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }
    public ResultInfo AuditANPRUpdate(PostInceptionANPRVM model, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_update_vrn]",
            SQLAction = "u",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "postincp_id" , Value = model.PostInceptionId},
                new DbParam { Param = "cch_class" , Value = model.CchClass},
                new DbParam { Param = "veh_no" , Value = model.VehNO},
                new DbParam { Param = "axle_count", Value = model.AxleCount},
                new DbParam { Param = "audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }
    public ResultInfo AuditANPRMarkOK(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_mark_ok]",
            SQLAction = "o",
            Parameters = new List<DbParam>
            {
                new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                new  DbParam { Param = "audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }

    public List<PostInceptionANPRModel>? AuditANPRList
        (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string? cch_class = null, string? veh_no = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_select_toll]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  = to_dt },
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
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
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                AuditVehNo = row["front_veh_no"].ToString(),
                AuditVehClass = row["cch_class"].ToString(),
                AuditAxleCount = row["axle_count"].ToString(),
                IsAllowedEdit = row["allowed_edit"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                IsPlateTempered = row["is_plate_tempered"].ToBool(),
                VehClass = row["veh_class"].ToString(),
                TotalCount = row["tot_count"].ToString()
            });
        }
        return list;
    }

    public List<PostInceptionANPRModel>? AuditANPRUndoList(string audit_by)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_undo_list]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "audit_by", Value  = audit_by }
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
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                AuditVehNo = row["front_veh_no"].ToString(),
                AuditVehClass = row["cch_class"].ToString(),
                AuditAxleCount = row["axle_count"].ToString(),
                IsAllowedEdit = row["allowed_edit"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
            });
        }
        return list;
    }

    public ResultInfo AuditANPR_Undo(string PostInceptionId, string UndoBy)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_undo]",
            SQLAction = "u",
            Parameters = new List<DbParam>
            {
               new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
               new  DbParam { Param = "undo_by" , Value = UndoBy},
            }
        }.Execute();
    }

    public List<PostInceptionANPRModel>? AuditANPRUVList
        (DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type, string? cch_class = null, string? veh_no = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_postincp].[audit_anpr_select_uv]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  = to_dt },
                new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)},
                new DbParam { Param = "cch_class", Value  = (cch_class!=""?cch_class:null)},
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
                FirstCamRecording = row["front_cam_recording"].ToString(),
                LastCamRecording = row["rear_cam_recording"].ToString(),
                AuditVehNo = row["front_veh_no"].ToString(),
                AuditVehClass = row["cch_class"].ToString(),
                AuditAxleCount = row["axle_count"].ToString(),
                IsAllowedEdit = row["allowed_edit"].ToString(),
                ImgLocation = row["img_loc"].ToString(),
                IsPlateTempered = row["is_plate_tempered"].ToBool(),
                VehClass = row["veh_class"].ToString(),
                TotalCount = row["tot_count"].ToString()
            });
        }
        return list;
    }








    public List<AuditAnprModel>? List(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null, string? tag_id = null, string? veh_no = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_get_list]",
            SQLAction ="select",
            Parameters = new List<DbParam>
        {
             new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },
                new DbParam { Param = "lane_id", Value  = lane_id },
                new DbParam { Param = "veh_no", Value  = veh_no },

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
            });
        }

        return list;
    }

    public AuditAnprModel? Get(string inception_id, string gantry)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_get_dets]",
            Parameters = new List<DbParam> {
                new DbParam { Param = "inception_id", Value = inception_id },
                new DbParam { Param = "gantry", Value = gantry },
            }
        }.ExecuteDataSet();

        if (rInfo.HasError) return null;
        var dataSet = rInfo.Object as DataSet;
        DataTable Dt = dataSet.Tables[0];
        AuditAnprModel model = null;

        if (Dt != null && Dt.Rows.Count == 1)
        {
            var row = Dt.Rows[0];
            model = new AuditAnprModel
            {
                InceptionId = row["inception_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
               // EntryDt = row["entry_dt"].ToDate(),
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
               // IsReady = row["is_ready"].ToBool(),
               EventPolicyMsg = row["event_policy_msg"].ToString(),
            };
        }

        return model;
    }

    public ResultInfo AuditANPRTxn(AuditAnprModel model)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_update]",
            Parameters = new List<DbParam>
                {
                   new  DbParam { Param = "inception_id" , Value = model.InceptionId},
                   new  DbParam { Param = "@gantry" , Value = model.Gantry},
                   new  DbParam { Param = "new_status" , Value = model.NewStatus},
                   new  DbParam { Param = "new_veh_no" , Value = model.NewVehNo},
                }
        }.Execute();
    }

    public AuditAnprModel? GetNextRecord(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null, string? tag_id = null, string? veh_no = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_get_list]",
            SQLAction = "select-next-txn",
            Parameters = new List<DbParam>
        {
             new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                new DbParam { Param = "gantry", Value  = gantry },
                new DbParam { Param = "lane_id", Value  = lane_id },
                new DbParam { Param = "veh_no", Value  = veh_no },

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
            };
        }

        return model;
    }

    
    //public ResultInfo AuditANPRMarkOK(PostInceptionANPRModel model)
    //{
    //    return new DbTools(Info.DbConnection)
    //    {
    //        Command = "[postincp].[audit_anpr]",
    //        SQLAction = "Mark-Ok",
    //        Parameters = new List<DbParam>
    //            {
    //               new  DbParam { Param = "postincp_id" , Value = model.PostInceptionId},
    //            }
    //    }.Execute();
    //}
    
    
    
    
    



    
    
    public List<PostInceptionANPRModel>? ReAuditANPRList(DateTime from_dt, DateTime to_dt, string gantry, string? lane_id = null, string? tag_id = null, string? veh_no = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_reaudit]",
            SQLAction = "select",
            Parameters = new List<DbParam>
        {
            new DbParam { Param = "from_dt", Value  = from_dt },
            new DbParam { Param = "to_dt", Value  = to_dt },
            new DbParam { Param = "gantry", Value  = gantry },
        }
        }.ExecuteTable();

        if (rInfo.HasError) return null;
        if (rInfo.Table == null) return null;

        var list = new List<PostInceptionANPRModel>();

        foreach (DataRow row in rInfo.Table.Rows)
        {
            list.Add(new PostInceptionANPRModel
            {
                InceptionId = row["inception_id"].ToLong(),
                PostInceptionId = row["postincp_id"].ToLong(),
                Gantry = row["gantry"].ToString(),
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
                IsRejected = row["is_rejected"].ToBool(),
                IsReady = row["is_ready"].ToBool(),
                EventPolicyId = row["event_policy_id"].ToString(),
                FirstCamRecording = row["first_cam_recording"].ToString(),
                LastCamRecording = row["last_cam_recording"].ToString(),
                AuditVehNo = row["front_veh_no"].ToString(),
                AuditVehClass = row["cch_class"].ToString(),
                AuditAxleCount = row["axle_count"].ToString(),
                IsAllowedEdit = row["allowed_edit"].ToString(),
            });
        }

        return list;
    }
    public ResultInfo ReAuditANPRMarkOK(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_reaudit]",
            SQLAction = "Mark-Ok",
            Parameters = new List<DbParam>
            {
               new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
               new  DbParam { Param = "anpr_audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }
    public ResultInfo ReAuditANPRMarkFake(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_reaudit]",
            SQLAction = "Mark-Fake",
            Parameters = new List<DbParam>
                {
                   new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                   new  DbParam { Param = "anpr_audit_by" , Value = anpr_audit_by},
                }
        }.Execute();
    }
    public ResultInfo ReAuditANPRMarkNonTollable(string PostInceptionId, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_reaudit]",
            SQLAction = "Mark-NonTollable",
            Parameters = new List<DbParam>
            {
                new  DbParam { Param = "postincp_id" , Value = PostInceptionId},
                new  DbParam { Param = "anpr_audit_by" , Value = anpr_audit_by},
            }
        }.Execute();
    }
    public ResultInfo ReAuditANPRUpdate(PostInceptionANPRVM model, string anpr_audit_by)
    {
        return new DbTools(Info.DbConnection)
        {
            Command = "[postincp].[audit_anpr_reaudit]",
            SQLAction = "Update",
            Parameters = new List<DbParam>
        {
            new  DbParam { Param = "postincp_id" , Value = model.PostInceptionId},
            new  DbParam { Param = "cch_class" , Value = model.CchClass},
            new  DbParam { Param = "veh_no" , Value = model.VehNO},
            new DbParam{ Param="axle_count", Value= model.AxleCount},
             new  DbParam { Param = "anpr_audit_by" , Value = anpr_audit_by},
        }
        }.Execute();
    }
    
}