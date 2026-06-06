using DataAndModels.DataModels.Inception;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataModels.PairedData.VM
{
    public class PairedDataVM : VMBase
    {
        // data --
        public List<PairedDataModel>? Folder { get; set; }
        public ResultInfo? Result { get; set; }
        // dropdowns --
        public List<SelectListItem>? GantryDropDown { get; set; }
        public List<SelectListItem>? GantryDirDropDown { get; set; }
        public List<SelectListItem>? GantryTypeDropDown { get; set; }
        public List<SelectListItem>? CCHClassDropDown { get; set; }
        public List<SelectListItem>? LaneDropDown { get; set; }

        // filters --
        public DateTime FromDateFilter { get; set; }
        public DateTime ToDateFilter { get; set; }
        public string GantryFilter { get; set; }
        public string GantryDirFilter { get; set; }
        public string GantryTypeFilter { get; set; }
        public string? LaneIDFilter { get; set; }
        public string? CCHClassFilter { get; set; }
        public string? TagIDFilter { get; set; }
        public string? VehNoFilter { get; set; }
    }
}
