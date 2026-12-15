using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.ViewModels
{
    public class LoginViewModel //viewmodel yazmamızın sebebi veteriner gibi classlarda kullanıcya özel propertyleri kimseye göstermek istemiyoruz
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = string.Empty;

        [Display(Name = "Beni hatırla")]
        public bool BeniHatirla { get; set; }
    }
}
