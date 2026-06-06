using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;

namespace DataAndModels.DataModels.Inception.VM;

public class InceptionRadarVM : VMBase
{
    // data --
    public List<InceptionRadarModel>? Folder { get; set; }

    public ResultInfo? Result { get; set; }

    // dropdowns --
    public List<SelectListItem>? GantryDropDown { get; set; }
    public List<SelectListItem>? CCHClassDropDown { get; set; }
    public List<SelectListItem>? LaneDropDown { get; set; }

    // filters --
    public DateTime FromDateFilter { get; set; }
    public DateTime ToDateFilter { get; set; }
    public string GantryFilter { get; set; }
    public string? LaneIDFilter { get; set; }
    public string? CCHClassFilter { get; set; }
    public string? TagIDFilter { get; set; }
}
