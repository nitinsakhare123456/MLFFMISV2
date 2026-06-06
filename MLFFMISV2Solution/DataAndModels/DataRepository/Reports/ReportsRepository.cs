using DataAndModels.DataModels.Inception;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.Reports;

public class ReportsRepository
{
    public DataTable DataValidationList(DateTime from_dt, DateTime to_dt)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "",
            SQLAction = "",
            Parameters = new List<DbParam>
                {
                    new DbParam { Param = "@from_dt", Value = from_dt },
                    new DbParam { Param = "@to_dt", Value = to_dt },
                }
        }.ExecuteTable();

        return resultInfo.Table;
    }
    public DataTable LivePostIncpANPRData()
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_live_postincp_anpr_data]",
            SQLAction = "select",
            //Parameters = new List<DbParam>
            //{
            //    new DbParam { Param = "@gantry_dir", Value = gantry_dir }
            //}
        }.ExecuteTable();

        return resultInfo.Table;
    }
    public DataTable LivePostIncpANPRDataDetails(string postincp_id, string gantry)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_live_postincp_anpr_data]",
            SQLAction = "details",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "@postincp_id", Value = postincp_id },
                new DbParam { Param = "gantry_dir", Value = gantry },
            }
        }.ExecuteTable();

        return resultInfo.Table;
    }
    public DataTable ANPRAccuracySummaryByVRNAndClass(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {

        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_anpr_accuracy_summary_by_vrnandclass]",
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
    public DataTable ConsolidatedSummary(DateTime from_dt, DateTime to_dt, string gantry)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[rept].[]",
            SQLAction = "select",
            Parameters = new List<DbParam>
                {
                    new DbParam { Param = "@from_dt", Value = from_dt },
                    new DbParam { Param = "@to_dt", Value = to_dt },
                    new DbParam { Param = "@gantry", Value = gantry },
                }
        }.ExecuteTable();
        return resultInfo.Table;
    }


}
