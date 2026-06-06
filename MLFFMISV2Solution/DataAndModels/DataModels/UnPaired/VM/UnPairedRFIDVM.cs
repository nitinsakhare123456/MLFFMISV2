using DataAndModels.DataModels.Inception;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.UnPaired.VM
{
    public class UnPairedRFIDVM : VMBase
    {
        // data --
        public List<UnPairedRFIDModel>? Folder { get; set; }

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
}
