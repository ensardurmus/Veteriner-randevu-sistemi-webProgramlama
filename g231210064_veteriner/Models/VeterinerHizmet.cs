using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.Models
{
    public class VeterinerHizmet
    {
        [Key]
        public int VeterinerHizmetId { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; } 
    }
}
