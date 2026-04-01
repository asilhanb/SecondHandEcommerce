using System.ComponentModel.DataAnnotations;
using SecondHandEcommerce.Models;

namespace SecondHandEcommerce.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Adres alanı zorunludur.")]
        [Display(Name = "Adres")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Şehir alanı zorunludur.")]
        [Display(Name = "Şehir")]
        public string City { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Display(Name = "Telefon")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Kart üzerindeki isim zorunludur.")]
        [Display(Name = "Kart Üzerindeki İsim")]
        public string CardHolderName { get; set; }

        [Required(ErrorMessage = "Kart numarası zorunludur.")]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Kart numarası 16 haneli olmalıdır.")]
        [Display(Name = "Kart Numarası")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Son kullanma tarihi zorunludur.")]
        [Display(Name = "Son Kullanma Tarihi (AA/YY)")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$", ErrorMessage = "Geçerli bir tarih giriniz (Örn: 12/25)")]
        public string ExpirationDate { get; set; }

        [Required(ErrorMessage = "CVV kodu zorunludur.")]
        [RegularExpression(@"^[0-9]{3,4}$", ErrorMessage = "Geçerli bir CVV giriniz.")]
        [Display(Name = "CVV")]
        public string CVV { get; set; }

        // Sepet özetini göstermek için
        public Cart? Cart { get; set; }
    }
}
