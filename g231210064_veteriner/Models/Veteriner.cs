using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class Veteriner
    {
        [Key]
        public int VeterinerId { get; set; }

        [Display(Name = "Kullanıcı Hesabı")]
        public string? UserId {get; set; }
        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Veteriner adını girmek zorunludur!")]
        [StringLength(100, ErrorMessage = "Veteriner adı en fazla 100 karakter olmalıdır.")]
        [Display(Name = "Veteriner Adı")]
        public string VeterinerAdi { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı kısmı boş bırakılamaz!")]
        [StringLength(250,MinimumLength = 2, ErrorMessage = "En az 2 karakterli olmak zorundadır.")]
        public string UzmanlikAlani { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir klinik seçiniz.")]//required yeterli olmayacağından bunu kullandık
        [Display(Name = "Klinik")]
        public int KlinikId { get; set; } //Klinik classındaki KlinikId bu sefer farklı rolde veteriner hangi kliniğe bağlı onu gösterir

        
        public Klinik? Klinik { get; set; } //kod yazarken veteriner.Klinik.ad diye direkt erişebilirim bu şekilde 
        // ? boş olabilir demek
        //kısaca navigation property anlamına geliyor bununla beraber gezebiliyorum veritabanında 

        public ICollection<VeterinerHizmet> VeterinerHizmetleri { get; set; } = new List<VeterinerHizmet>();
        //birden çok a ilişki için yazıldı 

        public ICollection<Musaitlik> Musaitlikler { get; set; } = new List<Musaitlik>();
    }
}
