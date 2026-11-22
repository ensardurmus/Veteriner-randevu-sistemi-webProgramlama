using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class Randevu
    {
        [Key]
        public int RandevuId { get; set; }

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }

        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DataType(DataType.Time)]
        public DateOnly Tarih {  get; set; }

        [Required(ErrorMessage = "Bu alan boş bırakılamaz!")]
        [DataType(DataType.Time)]
        [Display(Name = "Başlangıç Saati")]
        public TimeOnly BaslangicSaati {  get; set; }

        [Display(Name = "Süre(dk)")]
        public int SureDakika { get; set; }

        public float Ucret {  get; set; }

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        [StringLength(2000)]
        [Display(Name = "Muayene Notu")]
        public string? MuayeneNotu { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    }
}
