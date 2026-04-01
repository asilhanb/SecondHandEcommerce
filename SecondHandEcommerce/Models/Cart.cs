using System.ComponentModel.DataAnnotations;

namespace SecondHandEcommerce.Models
{
    public class Cart
    {
        public int Id { get; set; }

        // Sepet kime ait? (Kullanıcı eşleşmesi)
        public string UserId { get; set; }

        // Sepetteki ürünler listesi
        public virtual List<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}