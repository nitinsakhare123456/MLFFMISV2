using System.ComponentModel.DataAnnotations;

namespace WebMIS.Models.VM
{
    public class PortalLoginVM
    {
        
        public string? Error { get; set; } = null;

       

        [Display(Name = "Login Id", Prompt = "enter username")]
        [Required(ErrorMessage = "Required!")]
        public string LoginId { get; set; } = string.Empty;

        [Display(Name = "Password", Prompt = "enter password")]
        [Required(ErrorMessage = "Required!")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; } = false;

        public string? ReturnUrl { get; set; }
        public ResultInfo? Result { get; set; } = null;
    }
}
