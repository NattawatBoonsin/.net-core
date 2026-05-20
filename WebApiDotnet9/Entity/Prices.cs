using System.ComponentModel.DataAnnotations;

namespace WebApiDotnet9.Entity
{
    public class Prices
    {
        [Key]
        public int PriceId { get; set; }
        [Required(ErrorMessage = "กรุณากรอกราคาหมูย่าง")]
        [Display(Name ="ราคาหมูย่างต่อกิโลกรัม")]
        public int PricePig {  get; set; }
        [Required(ErrorMessage = "กรุณากรอกน้ำหนัก")]
        [Display(Name ="ตั้งเเต่")]
        public decimal MinWeight{ get; set; }
        [Required(ErrorMessage = "กรุณากรอกน้ำหนัก")]
        [Display(Name = "ถึง")]
        public decimal MaxWeight { get; set; }
        public enum SizePriceType
        {
            S,
            M,
            L
        }
        [Required(ErrorMessage = "กรุณาเลือกไซส์หมู")]
        [Display(Name = "ไซส์หมู")]
        public SizePriceType SizePrice { get; set; }
    }
}
