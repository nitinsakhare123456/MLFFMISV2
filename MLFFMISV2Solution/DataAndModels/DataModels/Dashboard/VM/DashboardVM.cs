using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System.Data;

namespace DataAndModels.DataModels.Dashboard.VM
{
    public class DashboardVM : VMBase
    {
        public DataSet SummaryDS { get; set; }
        public DataTable SummaryTable { get; set; }
        public DateTime FromDateFilter { get; set; }
        public DateTime ToDateFilter { get; set; }
        public string GantryDirFilter { get; set; }
        public string GantryTypeFilter { get; set; }
        public string Id { get; set; }
        public List<SelectListItem>? GantryDirDropDown { get; set; }
        public List<SelectListItem>? GantryTypeDropDown { get; set; }
    }
}
