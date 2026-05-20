using System.ComponentModel.DataAnnotations;

namespace WebApiDotnet9.ViewModel
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "กรุณาใส่อีเมล")]
        [EmailAddress]
        [Display(Name = "อีเมล")]
        public string Email { get; set; }
    }
}
