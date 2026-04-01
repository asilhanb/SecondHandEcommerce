namespace SecondHandEcommerce.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; } // O anki satış fiyatı (Fiyat sonradan değişse bile burası sabit kalmalı)
        
        public string Status { get; set; } = "Sipariş Alındı"; // Sipariş Alındı, Hazırlanıyor, Kargoya Verildi, Teslim Edildi, İptal Edildi
    }
}