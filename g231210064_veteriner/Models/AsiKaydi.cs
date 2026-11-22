using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class AsiKaydi
    {
        [Key]
        public int AsiKaydiId { get; set; }

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Yapıldığı Tarih")]
        public DateOnly YapildigiTarih { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
        public DateOnly? SonrakiDozTarihi { get; set; }
    }
}
