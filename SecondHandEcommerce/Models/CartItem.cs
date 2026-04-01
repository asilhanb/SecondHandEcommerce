using System.ComponentModel.DataAnnotations;

namespace SecondHandEcommerce.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        // Hangi Sepete ait?
        public int CartId { get; set; }
        public virtual Cart Cart { get; set; }

        // Hangi Ürün?
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        // Adet (İkinci el olduğu için genelde 1 olacak ama standart yapalım)
        public int Quantity { get; set; }
    }
}