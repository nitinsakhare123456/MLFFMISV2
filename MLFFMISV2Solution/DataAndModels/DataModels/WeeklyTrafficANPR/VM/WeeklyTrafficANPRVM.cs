using DataAndModels.DataModels.WeeklyTrafficANPR;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.WeeklyTrafficANPR.VM
{
    public class WeeklyTrafficANPRVM : VMBase
    {
        // data --
        public List<WeeklyTrafficANPRModel>? Folder { get; set; }

        public ResultInfo? Result { get; set; }

        // dropdowns --
        public List<SelectListItem>? LaneDropDown { get; set; }

        // filters --
        public DateTime FromDateFilter { get; set; }
        public DateTime ToDateFilter { get; set; }
        public string? LaneIDFilter { get; set; }
    }
}
