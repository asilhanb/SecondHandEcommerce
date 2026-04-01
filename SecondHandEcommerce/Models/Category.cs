using System.ComponentModel.DataAnnotations;

namespace SecondHandEcommerce.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        public string Name { get; set; }

        public string Description { get; set; }

        // Alt kategoriler için (Parent-Child ilişkisi) opsiyonel
        public int? ParentCategoryId { get; set; }
        public Category ParentCategory { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}