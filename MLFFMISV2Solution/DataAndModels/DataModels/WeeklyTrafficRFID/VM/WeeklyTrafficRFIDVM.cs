using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.WeeklyTrafficRFID.VM
{
    public class WeeklyTrafficRFIDVM : VMBase
    {
        // data --
        public List<WeeklyTrafficRFIDModel>? Folder { get; set; }

        public ResultInfo? Result { get; set; }

        // dropdowns --
        public List<SelectListItem>? LaneDropDown { get; set; }

        // filters --
        public DateTime FromDateFilter { get; set; }
        public DateTime ToDateFilter { get; set; }
        public string? LaneIDFilter { get; set; }
    }
}
