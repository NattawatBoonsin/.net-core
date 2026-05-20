using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApiDotnet9.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "กรุณาใส่อีเมล")]
        [EmailAddress]
        [Display(Name ="อีเมล")]
        public string Email { get; set; }
        [Required(ErrorMessage = "กรุณาใส่รหัสผ่าน")]
        [DataType(DataType.Password)]
        [Display(Name ="รหัสผ่าน")]
        public string Password { get; set; }
        [Display(Name = "จดจำฉันไว้?")]
        public bool RememberMe { get; set; }  
    }
}
