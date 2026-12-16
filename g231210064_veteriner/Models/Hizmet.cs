using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class Hizmet
    {
        [Key]
        public int HizmetId { get; set; }

        [Required(ErrorMessage = "Hizmet adı alanı zorunludur.")]
        [StringLength(120, ErrorMessage = "Hizmet adı alanında maksimum karakter sayısı 120'dir.")]

        public string HizmetAdi { get; set; }

        [Required(ErrorMessage = "Bu alanı doldurmak zorunludur.")]
        [Range(2,400, ErrorMessage = "En az 2 en çok 400 dakika girilebilir.")]
        public int SureDakika { get; set; }

        [Required(ErrorMessage = "Ücret zorunludur.")]
        [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100.000 arasında olmalıdır.")]
        [Display(Name = "Ücret (TL)")]
        public decimal Ucret {  get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir klinik seçiniz.")]
        [Display(Name = "Klinik")]
        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        public ICollection<VeterinerHizmet> VeterinerHizmetleri { get; set; } = new List<VeterinerHizmet>();

    }
}
