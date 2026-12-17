using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class Musaitlik
    {
        [Key]
        public int MusaitlikId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir veteriner seçiniz.")]
        [Display(Name = "Veteriner")]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Required(ErrorMessage = "Gün zorunludur.")]
        [Display(Name = "Gün")]
        public DayOfWeek Gun { get; set; }

        [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
        [DataType(DataType.Time)]
        [Display(Name = "Başlangıç Saati")]
        public TimeOnly BaslangicSaati { get; set; }

        [Required(ErrorMessage = "Bitiş saati zorunludur.")]
        [DataType(DataType.Time)]
        [Display(Name = "Bitiş Saati")]
        public TimeOnly BitisSaati { get; set; }
    }
}