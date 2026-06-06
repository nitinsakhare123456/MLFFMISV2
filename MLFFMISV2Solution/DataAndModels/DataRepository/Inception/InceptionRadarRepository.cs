using DataAndModels.DataModels.Inception;
using NeelabhCoreTools.SqlClient;
using System.Data;
using System.Formats.Asn1;

namespace DataAndModels.DataRepository.Inception;

public class InceptionRadarRepository
{
    

    public ResultInfo List(DateTime from_dt, DateTime to_dt, string? gantry = null)
    {
        var rInfo = new DbTools(Info.DbConnection)
        {
            Command = "[n_z_rept].[sp_radar_data]",
           // SQLAction = "summary",
            Parameters = new List<DbParam>
                {
                  new DbParam { Param = "from_time", Value  = from_dt},
                  new DbParam { Param = "to_time", Value  =  to_dt},
                  new DbParam { Param = "gantry", Value  = gantry },
                }
        }.ExecuteDataSet();
        return rInfo;
    }
    
}
