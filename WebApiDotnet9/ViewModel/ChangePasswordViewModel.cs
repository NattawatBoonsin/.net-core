using System.ComponentModel.DataAnnotations;

namespace WebApiDotnet9.ViewModel
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "กรุณาใส่อีเมล")]
        [EmailAddress]
        [Display(Name ="อีเมล")]
        public string Email { get; set; }
        [Required(ErrorMessage = "กรุณาใส่รหัสผ่าน")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "The {0} must be at {2} and at max {1} charecters long.")]
        [DataType(DataType.Password)]
        [Display(Name = "รหัสผ่านใหม่")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "กรุณายืนยันรหัสผ่าน")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "รหัสผ่านไม่ตรงกัน")]
        [Display(Name ="ยืนยันรหัสผ่านใหม่")]
        public string ConfirmNewPassword { get; set; }
    }
}
