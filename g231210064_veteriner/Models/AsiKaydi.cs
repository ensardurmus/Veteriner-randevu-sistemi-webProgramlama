using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class AsiKaydi : IValidatableObject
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

        // Kaydı giren veteriner. Boşsa kaydı hayvan sahibi girmiştir.
        [Display(Name = "Kaydeden Veteriner")]
        public int? VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);

            if (YapildigiTarih > bugun)
                yield return new ValidationResult(
                    "Yapıldığı tarih bugünden sonra olamaz.",
                    new[] { nameof(YapildigiTarih) });

            if (SonrakiDozTarihi.HasValue && SonrakiDozTarihi.Value <= YapildigiTarih)
                yield return new ValidationResult(
                    "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır.",
                    new[] { nameof(SonrakiDozTarihi) });
        }
    }
}
