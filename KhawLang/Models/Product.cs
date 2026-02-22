using System.ComponentModel.DataAnnotations;

namespace KhawLang.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        public string? Productname { get; set; }
        public string? Description { get; set; }
        public string? Picture { get; set; }
        public string? Price { get; set; }
        public string? Nutrition1 { get; set; }
        public string? Nutrition2 { get; set; }
        public string? Iningredient { get; set; }

    }
}
