using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations.Schema;

namespace KhawLang.Models
{
    [Table("CartDetail")]
    public class CartDetail
    {
        public int Id { get; set; }
        [Required]
        public int ShoppingCartId { get; set; }
        [Required]
        public int MealId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int UnitPrice { get; set; }   
        public Meal Meal { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
    }
}
