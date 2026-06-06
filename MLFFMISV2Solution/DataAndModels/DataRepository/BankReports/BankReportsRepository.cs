using DataAndModels.DataModels.BankReports;
using DataAndModels.DataModels.Inception;
using NeelabhCoreTools.SqlClient;
using System.Data;

namespace DataAndModels.DataRepository.Reports;

public class BankReportsRepository
{
    public DataTable RequestPay(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_bank_request_pay]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                //new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                //new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();

        return resultInfo.Table;

    }
    public DataTable RevenueReport(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_bank_revenue_report]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                //new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                //new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();
        return resultInfo.Table;
    }
    public DataTable ReconciliationSummary(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_bank_cch_reconcilation_summary]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                //new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                //new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();

        return resultInfo.Table;

    }
    public DataTable ConsolidatedReport(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_bank_consolidated_report]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                //new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                //new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();

        return resultInfo.Table;

    }
    public DataTable ReconciliationDetails(DateTime from_dt, DateTime to_dt, string gantry_dir, string gantry_type)
    {
        ResultInfo resultInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_bank_reconcilation_details]",
            SQLAction = "s",
            Parameters = new List<DbParam>
            {
                new DbParam { Param = "from_dt", Value  = from_dt },
                new DbParam { Param = "to_dt", Value  =  to_dt},
                //new DbParam { Param = "gantry_dir", Value  = (gantry_dir!=""?gantry_dir:null) },
                //new DbParam { Param = "gantry_type", Value  = (gantry_type!=""?gantry_type:null)}
            }
        }.ExecuteTable();

        return resultInfo.Table;

    }
}
