using DataAndModels.DataModels.AuditAnpr;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System.Data;

namespace DataAndModels.DataModels.Inception.VM;

public class PostInceptionANPRVM : VMBase
{
    // data --
    public List<PostInceptionANPRModel>? Folder { get; set; }
    public PostInceptionANPRModel? File { get; set; }
    public ResultInfo? Result { get; set; }
    public List<PostInceptionANPRModel>? FolderList { get; set; }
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
    public string GantryFilter { get; set; }
    public string GantryTypeFilter { get; set; }
    public string GantryDirFilter { get; set; }
    public string? LaneIDFilter { get; set; }
    public string? CCHClassFilter { get; set; }
    public string? VehNoFilter { get; set; }
    public string? EventPolicyFilter { get; set; }
    public string? AuditStatusFilter { get; set; }
    public string Data_Ids { get; set; }

    public string PostInceptionId { get; set; }
    public string VehNO { get; set; }
    public string CchClass { get; set; }
    public string AxleCount { get; set; }

    public DataTable DataTable { get; set; }
}
