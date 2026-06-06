using Microsoft.AspNetCore.Mvc.Rendering;
using NeelabhMVCTools.Utilities;
using System.ComponentModel.DataAnnotations;


namespace DataAndModels.DataModels.User.VM
{
    public class UserVM : VMBase
    {
        public UserModel? File { get; set; }
        public List<UserModel>? Folder { get; set; }

        [Display(Name = "Group")]
        public int? GroupFilter { get; set; }

        [Display(Name = "Status")]
        public bool? StatusFilter { get; set; }

        public List<SelectListItem>? GroupDropdown { get; set; }

    }
}
