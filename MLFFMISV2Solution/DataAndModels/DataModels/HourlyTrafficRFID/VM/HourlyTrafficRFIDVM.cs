using DataAndModels.DataModels.HourlyTrafficRFID;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.HourlyTrafficRFID.VM
{
    public class HourlyTrafficRFIDVM : VMBase
    {
        // data --
        public List<HourlyTrafficRFIDModel>? Folder { get; set; }

        public ResultInfo? Result { get; set; }

        // dropdowns --
        public List<SelectListItem>? LaneDropDown { get; set; }

        // filters --
        public DateTime FromDateFilter { get; set; }
        public DateTime ToDateFilter { get; set; }
        public string? LaneIDFilter { get; set; }
    }
}
