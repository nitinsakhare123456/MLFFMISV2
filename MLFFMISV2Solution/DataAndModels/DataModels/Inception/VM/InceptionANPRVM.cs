using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;

namespace DataAndModels.DataModels.Inception.VM;

public class InceptionANPRVM : VMBase
{
    // data --
    public List<InceptionANPRModel>? Folder { get; set; }

    public ResultInfo? Result { get; set; }

    // dropdowns --
    public List<SelectListItem>? GantryDropDown { get; set; }
    public List<SelectListItem>? CCHClassDropDown { get; set; }
    public List<SelectListItem>? LaneDropDown { get; set; }
    public List<SelectListItem>? GantryDirDropDown { get; set; }
    public List<SelectListItem>? GantryTypeDropDown { get; set; }
    
    // filters --
    public DateTime FromDateFilter { get; set; }
    public DateTime ToDateFilter { get; set; }
    public string GantryFilter { get; set; }
    public string? LaneIDFilter { get; set; }
    public string? CCHClassFilter { get; set; }  
   public string? VehNoFilter { get; set; }
    public string? EventPolicyFilter { get; set; }

    public string GantryDirFilter { get; set; }
    public string GantryTypeFilter { get; set; }
}
