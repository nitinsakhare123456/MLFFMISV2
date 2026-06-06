using System.ComponentModel.DataAnnotations;
namespace DataAndModels.DataModels.User;
public class UserModel
{
    public int Id { get; set; }



    [Display(Name = "Group")]
    public int GroupId { get; set; }
    
    [Required(ErrorMessage = "Name is required!")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Gender is required!")]
    public string Gender { get; set; } = string.Empty;
    
    //[Required(ErrorMessage = "Mobile is required!")]
    public string? Mobile { get; set; } = null;
   
    //[Required(ErrorMessage = "Email is required!")]
    public string? Email { get; set; } = null;

    [Display(Name = "Status")]
    public bool IsActive { get; set; }

    // additional --
    public string? GroupName { get; set; }
    public string? EncId { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
}
