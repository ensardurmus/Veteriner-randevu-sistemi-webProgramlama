using System.ComponentModel.DataAnnotations;


namespace g231210064_veteriner.ViewModels
{
    public class VeterinerFormViewModel
    {
        public int VeterinerId { get; set; }

        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakterli olabilir veteriner adı")]
        [Display(Name = "Veteriner Adı")]
        public string VeterinerAdi {  get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı boş bırakılamaz.")]
        [StringLength(250, MinimumLength = 2, ErrorMessage = "2 ile 250 karakter arasında olmalıdır.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen 1 klinik seçiniz.")]
        [Display(Name = "Klinik")]
        public int KlinikId { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta (giriş için)")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon alanı zorunludur doldurunuz.")]
        [RegularExpression(@"^0\d{10}$", ErrorMessage = "Telefon 0 ile başlamalı 11 haneli olmaı.")]
        public string Telefon { get; set; } = string.Empty;


        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string? Sifre {  get; set; }

        [Display(Name = "Verdiği Hizmetler")]
        public List<int> SeciliHizmetIdleri { get; set; } = new();
    }
}
