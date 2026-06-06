using DataAndModels.DataModels.PostInception;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.PostIncpMissing.VM;

public class PostIncpMissingRFIDVM : VMBase
{
    // data --
    public List<PostIncpMissingRFIDModel>? Folder { get; set; }

    // dropdowns --
    public List<SelectListItem>? GantryDropDown { get; set; }
    public List<SelectListItem>? CCHClassDropDown { get; set; }
    public List<SelectListItem>? LaneDropDown { get; set; }

    // filters --
    public DateTime FromDateFilter { get; set; }
    public DateTime ToDateFilter { get; set; }
    public string? GantryFilter { get; set; }
    public string? LaneIDFilter { get; set; }
    public string? CCHClassFilter { get; set; }
    public string? VehNoFilter { get; set; }
    public string? TagIDFilter { get; set; }
}
