using System.ComponentModel.DataAnnotations;

namespace SecondHandEcommerce.Models.ViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Ad")]
        public string FirstName { get; set; }

        [Display(Name = "Soyad")]
        public string LastName { get; set; }

        [Phone]
        [Display(Name = "Telefon Numarası")]
        public string PhoneNumber { get; set; }

        // Şifre değiştirme (opsiyonel)
        [DataType(DataType.Password)]
        [Display(Name = "Yeni Şifre (Boş bırakılabilir)")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Yeni Şifre Tekrar")]
        [Compare("NewPassword", ErrorMessage = "Şifreler uyuşmuyor.")]
        public string? ConfirmPassword { get; set; }
    }
}
