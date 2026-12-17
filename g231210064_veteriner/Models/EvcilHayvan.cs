using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace g231210064_veteriner.Models
{
    public class EvcilHayvan : IValidatableObject
    {
        [Key]
        public int HayvanId { get; set; }

        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur!")]
        [StringLength(50)]
        [Display(Name = "Hayvanın Adı")]
        public string HayvanAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur!")]
        [StringLength(50)]
        [Display(Name = "Tür")]
        public string HayvanTuru { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur!")]
        [StringLength(50)]
        [Display(Name = "Irk")]
        public string HayvanIrki { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateOnly DogumTarihi { get; set; }

        [Required(ErrorMessage = "Kilo zorunludur.")]
        [Range(0.1, 500, ErrorMessage = "Kilo 0,1 ile 500 arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public float Kilo {  get; set; }

        [Display(Name = "Fotoğraf")]
        public string? FotoYolu { get; set; } = string.Empty;

        public string? SahipId { get; set; } = string.Empty;
        public ApplicationUser? Sahip { get; set; } 

        public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();

        //attributelarda yapılmayan mantıksal kontroller
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);

            if (DogumTarihi > bugun)
                yield return new ValidationResult(
                    "Doğum tarihi bugünden sonra olamaz.",
                    new[] { nameof(DogumTarihi) });

            if (DogumTarihi < bugun.AddYears(-50))
                yield return new ValidationResult(
                    "Doğum tarihi 50 yıldan eski olamaz.",
                    new[] { nameof(DogumTarihi) });
        }
    }
}
