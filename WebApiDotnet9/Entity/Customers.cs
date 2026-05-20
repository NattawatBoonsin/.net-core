using System.ComponentModel.DataAnnotations;

namespace WebApiDotnet9.Entity
{
    public class Customers
    {
        [Key]
        public int CustomerId { get; set; }
        [Required(ErrorMessage = "กรุณากรอกชื่อลูกค้า")]
        [Display(Name = "ชื่อลูกค้า")]
        public string Name { get; set; }
        [Required(ErrorMessage = "กรุณากรอกหมายเลขโทรศัพท์มือถือ")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "สามารถใส่ตัวเลขได้เท่านั้น")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "หมายเลขโทรศัพท์ต้องมี 10 ตัว")]
        [Display(Name = "หมายเลขโทรศัพท์มือถือ")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "กรุณากรอกที่อยู่")]
        [Display(Name = "ที่อยู่ลูกค้า")]
        public string Address { get; set; }
        [Required(ErrorMessage = "กรุณาเลือกวันที่")]
        [DataType(DataType.Date)]
        [Display(Name = "วันที่รับสินค้า")]
        public DateTime OrderDate { get; set; }
        [Required(ErrorMessage = "กรุณากรอกเงินจองมัดจำ")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "สามารถใส่ตัวเลขได้เท่านั้น")]
        [Display(Name = "เงินจองมัดจำ")]
        public int Deposit { get; set; }
        public enum DeliveryType
        {
            [Display(Name ="รับเอง")]
            Pinkup,
            [Display(Name = "จัดส่ง")]
            Delivery,
            [Display(Name = "นัดรับ")]
            Dropoff
        }
        [Required(ErrorMessage = "กรุณาติ๊กรูปแบบการให้บริการ")]
        [Display(Name = "รูปแบบการให้บริการ")]
        public DeliveryType Delivery { get; set; }
        [StringLength(2000, ErrorMessage = "รายละเอียดต้องไม่เกิน 2000 ตัวอักษร")]
        [Required(ErrorMessage = "กรุณากรอกรายละเอียด")]
        [Display(Name = "รายละเอียด")]
        public string Detail { get; set; }
        public enum SizeType
        {
            S,
            M,
            L
        }
        [Required(ErrorMessage = "กรุณาเลือกไซส์หมูย่าง")]
        [Display(Name = "ไซส์หมูย่าง")]
        public SizeType Size { get; set; }
        public enum TypeType
        {
            [Display(Name = "นำหมูมาเอง")]
            Himself,
            [Display(Name = "จัดหาหมูให้ลูกค้า")]
            Myselt,
        }
        [Required(ErrorMessage = "กรุณาเลือกประเภท")]
        [Display(Name = "ประเภท")]
        public TypeType Type { get; set; }
    }
}
