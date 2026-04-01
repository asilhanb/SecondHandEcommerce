using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandEcommerce.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string ImageUrl { get; set; } // Resim dosya yolu

        public bool IsSold { get; set; } = false; // Satıldı mı?
        public bool IsActive { get; set; } = true; // Yayında mı?

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // İlişkiler
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        // Ürünü satan kullanıcı (Satıcı)
        public string SellerId { get; set; }
        [ForeignKey("SellerId")]
        public virtual ApplicationUser Seller { get; set; }
    }
}