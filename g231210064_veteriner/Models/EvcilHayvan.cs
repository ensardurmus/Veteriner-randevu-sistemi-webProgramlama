using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace g231210064_veteriner.Models
{
    public class EvcilHayvan
    {
        [Key]
        public int HayvanId { get; set; }
        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur!")]
        [StringLength(50)]
        [Display(Name = "Hayvanın Adı")]
        public string HayvanAdi { get; set; }

        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur!")]
        [StringLength(50)]
        [Display(Name = "Tür")]
        public string HayvanTuru { get; set; }

        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur!")]
        [StringLength(50)]
        [Display(Name = "Irk")]
        public string HayvanIrki { get; set; }

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateOnly DogumTarihi { get; set; }

        [Required(ErrorMessage = "Kilo zorunludur.")]
        [Range(0.1, 500, ErrorMessage = "Kilo 0,1 ile 500 arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public float Kilo {  get; set; }

        [Display(Name = "Fotoğraf")]
        public string? FotoYolu { get; set; }

        public string? SahipId { get; set; }

        public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    }
}
