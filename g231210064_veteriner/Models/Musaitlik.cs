using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class Musaitlik
    {
        [Key]
        public int MusaitlikId { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        [Display(Name = "Gün")]
        public DayOfWeek MusaitGun { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        [DataType(DataType.Time)]
        [Display(Name = "Başlangıç Saati")]
        public TimeOnly BaslangicSaati { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz.")]
        [DataType(DataType.Time)]
        [Display(Name = "Bitiş Saati")]
        public TimeOnly BitisSaati { get; set; }
    }
}
