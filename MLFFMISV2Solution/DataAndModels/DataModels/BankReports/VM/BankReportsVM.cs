
using DataAndModels.DataModels.BankReports;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System.Data;

namespace DataAndModels.DataModels.Inception.VM;

public class BankReportsVM : VMBase
{
    // data --
    public List<BankReportsModel>? Folder { get; set; }
    public BankReportsModel? File { get; set; }
    public ResultInfo? Result { get; set; }
    public List<BankReportsModel>? FolderList { get; set; }
    // dropdowns --
    public List<SelectListItem>? GantryDropDown { get; set; }
    public List<SelectListItem>? CCHClassDropDown { get; set; }
    public List<SelectListItem>? LaneDropDown { get; set; }
    public List<SelectListItem>? EventPolicyDropDown { get; set; }
    public List<SelectListItem>? GantryDirDropDown { get; set; }
    public List<SelectListItem>? GantryTypeDropDown { get; set; }
    

    // filters --
    public DateTime FromDateFilter { get; set; }
    public DateTime ToDateFilter { get; set; }
    public string MonthFilter { get; set; }
    public string YearFilter { get; set; }
    public string GantryFilter { get; set; }
    public string GantryTypeFilter { get; set; }
    public string GantryDirFilter { get; set; }
    public string? LaneIDFilter { get; set; }
    public string? CCHClassFilter { get; set; }
    public string? VehNoFilter { get; set; }
    

    public DataTable DataTable { get; set; }
}
