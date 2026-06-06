using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System.Data;

namespace DataAndModels.DataModels.Reports.VM;

public class ReportsVM : VMBase
{
    // filters --
    public DateTime FromDateFilter { get; set; }
    public DateTime ToDateFilter { get; set; }
    public string GantryFilter { get; set; }
    public string GantryDirFilter { get; set; }
    public DataTable? Table { get; set; }
    public DataTable? Table2 { get; set; }
    public string? PostIncpId { get; set; }
    public string? Gantry { get; set; }

    public List<SelectListItem>? GantryDropDown { get; set; }
    public List<SelectListItem>? GantryDirDropDown { get; set; }
    
}
