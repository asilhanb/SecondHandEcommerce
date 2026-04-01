using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SecondHandEcommerce.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        // Kullanıcının satıcı olması durumunda dükkan adı vb. eklenebilir.
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}