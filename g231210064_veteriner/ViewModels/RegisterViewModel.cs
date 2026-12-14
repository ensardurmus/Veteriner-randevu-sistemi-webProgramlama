using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad Soyad alanı boş bırakılamaz.")]
        [StringLength(100)]//en fazla 100 karakter olabilir 
        [DisplayName("Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-Mail alanı boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir posta giriniz.")]
        [DisplayName("E-Posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon alanı boş bırakılamaz.")]
        [RegularExpression(@"^0\d{10}$", ErrorMessage = "Telefon numarası 0 ile başlayıp totalde 11 haneli olsun.")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur başka türlü giremezsiniz.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre tekrarı zorunludur aynı şifreyi girip eşleştirmelisiniz.")]
        [DataType(DataType.Password)]
        [Compare("Sifre", ErrorMessage = "Şifreler eşleşmiyor.")]
        [Display(Name = "Şifre Tekrar")]
        public string SifreTekrar { get; set; } = string.Empty;
    } 
}
