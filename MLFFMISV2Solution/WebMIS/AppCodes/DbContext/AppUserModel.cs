using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMIS.AppCodes.DbContext;

public class AppUserModel : IdentityUser
{
    public int AccountNo { get; set; }
    
    [Column(TypeName = "nvarchar(450)")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Required!")]
    [Column(TypeName = "varchar(50)")]
    public string UserType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Required!")]
    [Column(TypeName = "datetime")]
    [Display(Name = "Add Date")]
    public DateTime AddDate { get; set; }

    // modify Mobile and Email fields --
    [Required(ErrorMessage = "Required!")]
    [Column(TypeName = "nvarchar(450)")]
    [Display(Name = "Mobile")]
    public override string PhoneNumber { get; set; } = string.Empty;

    [Column(TypeName = "nvarchar(256)")]
    [Display(Name = "Email")]
    public override string? Email { get; set; } = null;

    
}
