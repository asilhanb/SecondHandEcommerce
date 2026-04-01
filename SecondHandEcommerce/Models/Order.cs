using System.ComponentModel.DataAnnotations;

namespace SecondHandEcommerce.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; } // Satın alan kişi
        public ApplicationUser User { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalPrice { get; set; }

        public string OrderStatus { get; set; } = "Onaylandı"; // Sipariş Durumu

        // Adres Bilgileri
        [Required(ErrorMessage = "Adres başlığı gereklidir")]
        public string AddressTitle { get; set; } // Ev, İş, vb.

        [Required(ErrorMessage = "Adres gereklidir")]
        public string AddressLine1 { get; set; } // Mahalle, sokak, bina

        public string AddressLine2 { get; set; } // Daire, kat, vb. (opsiyonel)

        [Required(ErrorMessage = "Şehir gereklidir")]
        public string City { get; set; }

        [Required(ErrorMessage = "İlçe gereklidir")]
        public string District { get; set; }

        [Required(ErrorMessage = "Posta kodu gereklidir")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Telefon numarası gereklidir")]
        public string PhoneNumber { get; set; }

        public virtual List<OrderItem> OrderItems { get; set; }
    }
}