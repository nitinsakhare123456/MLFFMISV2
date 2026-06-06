using DataAndModels.DataModels.HourlyTrafficAnpr;
using DataAndModels.DataModels.Inception;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.HourlyTrafficAnpr.VM
{
    public class HourlyTrafficANPRVM : VMBase
    {
        // data --
        public List<HourlyTrafficANPRModel>? Folder { get; set; }

        public ResultInfo? Result { get; set; }

        // dropdowns --
        public List<SelectListItem>? LaneDropDown { get; set; }

        // filters --
        public DateTime FromDateFilter { get; set; }
        public DateTime ToDateFilter { get; set; }
        public string? LaneIDFilter { get; set; }
    }
}
