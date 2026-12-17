using Microsoft.AspNetCore.Identity;
using g231210064_veteriner.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class ApplicationUser : IdentityUser
    {
        //kullanıcı bir tür identity user olduğundan dolayı IdentityUser sınıfından miras aldık
        [Required(ErrorMessage = "Ad Soyad alanı boş bırakılamaz!")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "İletişim numarası bırakılmalıdır!")]
        [RegularExpression(@"^05\d{9}$", ErrorMessage = "Telefon numarası 05XXXXXXXX şeklinde olmalıdır!")]
        public string TelefonNo { get; set; }

        
        public string? McpAnahtarHash { get; set; }
    }
}
