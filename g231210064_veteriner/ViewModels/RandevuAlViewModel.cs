using System.ComponentModel.DataAnnotations;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.ViewModels
{
    public class RandevuAlViewModel
    {
        [Display(Name = "Hayvan")]
        public int? HayvanId { get; set; }

        [Display(Name = "Hizmet")]
        public int? HizmetId { get; set; }

        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        public DateOnly? Tarih { get; set; }

        // Arama sonucunda bulunan boş saatler
        public List<UygunSaat> UygunSaatler { get; set; } = new();

        public bool AramaYapildi { get; set; }
    }
}