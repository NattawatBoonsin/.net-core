using System.ComponentModel.DataAnnotations;

namespace WebApiDotnet9.ViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "กรุณาใส่ชื่อ")]
        [Display(Name = "ชื่อ")]
        public string Name { get; set; }
        [Required(ErrorMessage = "กรุณาใส่อีเมล")]
        [EmailAddress]
        [Display(Name = "อีเมล")]
        public string Email { get; set; }
        [Required(ErrorMessage = "กรุณาใส่รหัสผ่าน")]
        [StringLength(40,MinimumLength = 8,ErrorMessage = "{0} ต้องมีความยาวอย่างน้อย {2} และไม่เกิน {1} ตัวอักษร")]
        [DataType(DataType.Password)]
        [Display(Name = "รหัสผ่าน")]
        public string Password { get; set; }
        [Required(ErrorMessage = "กรุณายืนยันรหัสผ่าน")]
        [Compare("Password", ErrorMessage = "รหัสผ่านไม่ตรงกัน")]
        [DataType(DataType.Password)]
        [Display(Name = "ยืนยันรหัสผ่าน")]
        public string ConfirmPassword { get; set; }
    }
}
