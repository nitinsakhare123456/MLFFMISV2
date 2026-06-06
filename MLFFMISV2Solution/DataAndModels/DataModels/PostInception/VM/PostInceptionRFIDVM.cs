using DataAndModels.DataModels.PairedData;
using DataAndModels.DataModels.PostInception;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;

namespace DataAndModels.DataModels.Inception.VM;

public class PostInceptionRFIDVM : VMBase
{
    // data --
    public List<PostInceptionRFIDModel>? Folder { get; set; }
    public PostInceptionRFIDModel? File { get; set; }
    public PairRfidModel? AnprData { get; set; }


    public ResultInfo? Result { get; set; }
    // dropdowns --
    public List<SelectListItem>? GantryDropDown { get; set; }
    public List<SelectListItem>? GantryDirDropDown { get; set; }
    public List<SelectListItem>? GantryTypeDropDown { get; set; }
    public List<SelectListItem>? CCHClassDropDown { get; set; }
    public List<SelectListItem>? LaneDropDown { get; set; }
    public List<SelectListItem>? VehRegisteredDropDown { get; set; }
    public List<SelectListItem>? TagStatusDropDown { get; set; }
    public List<SelectListItem>? BlacklistStatusDropDown { get; set; }

    // filters --
    public DateTime FromDateFilter { get; set; }
    public DateTime ToDateFilter { get; set; }
    public string? GantryFilter { get; set; }
    public string? GantryDirFilter { get; set; }
    public string? GantryTypeFilter { get; set; }
    public string? LaneIDFilter { get; set; }
    public string? CCHClassFilter { get; set; }
    public string? TagIDFilter { get; set; }
    public string? VehNoFilter { get; set; }

    public long? PostInceptionId { get; set; }

    public string? VehRegisteredFilter { get;set; }
    public string? TagStatusFilter { get;set; }
    public string? BlacklistStatusFilter { get;set; }
}
