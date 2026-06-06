using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System.Data;

namespace DataAndModels.DataModels.AuditAnpr.VM
{
    public class AuditAnprVM : VMBase
    {
        // data --
        public List<AuditAnprModel>? Folder { get; set; }
        public AuditAnprModel? File { get; set; }
        public List<AuditAnprModel>? FolderList { get; set; }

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
        public string? VehNoFilter { get; set; }
        public DataTable Table { get; set; }
    }
}
