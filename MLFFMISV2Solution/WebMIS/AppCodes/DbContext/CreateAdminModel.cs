using System.ComponentModel.DataAnnotations;

namespace WebMIS.AppCodes.DbContext;

public class CreateAdminModel
{
    [Required(ErrorMessage = "Required!")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Required!")]
    public string Mobile { get; set; }

    [Required(ErrorMessage = "Required!")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Required!")]
    [Display(Name = "Login Id")]
    public string LoginId { get; set; }

    [Required(ErrorMessage = "Required!")]
    public string Password { get; set; }


    // for success/ error message --
    public ResultInfo? Result { get; set; }
}


