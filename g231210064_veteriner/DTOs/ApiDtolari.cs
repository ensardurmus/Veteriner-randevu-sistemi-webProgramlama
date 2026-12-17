using System.ComponentModel.DataAnnotations;

namespace g231210064_veteriner.DTOs
{
    // API'nin dışarıya döndürdüğü veri şekilleri. Entity'ler doğrudan dönmez.

    public record VeterinerDto(
        int VeterinerId, string AdSoyad, string UzmanlikAlani, string Klinik, List<string> Hizmetler);

    public record UygunVeterinerDto(int VeterinerId, string AdSoyad, List<string> Saatler);

    public record UygunSaatCevapDto(
        int HizmetId, string HizmetAdi, int SureDakika, DateOnly Tarih, List<UygunVeterinerDto> Veterinerler);

    public record HayvanDto(
        int HayvanId, string Ad, string Tur, string Irk, DateOnly DogumTarihi, float Kilo);

    public record AsiDto(
        int AsiKaydiId, string AsiAdi, DateOnly YapildigiTarih, DateOnly? SonrakiDozTarihi, string Kaydeden);

    public record YaklasanAsiDto(string AsiAdi, DateOnly Tarih, int KalanGun, bool Gecikti);

    public record AsiTakvimiDto(
        int HayvanId, string HayvanAdi, List<AsiDto> Gecmis, List<YaklasanAsiDto> Yaklasan);

    public record RandevuDto(
        int RandevuId, string Hayvan, string Hizmet, string Veteriner,
        DateOnly Tarih, string Saat, int SureDakika, decimal Ucret, string Durum);

    public record HizmetRaporDto(
        int HizmetId, string HizmetAdi, string Klinik, int RandevuSayisi, int TamamlananSayisi, decimal Ciro);

    // POST /api/randevular isteğinin gövdesi
    public class RandevuOlusturDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir hayvan seçiniz.")]
        public int HayvanId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir hizmet seçiniz.")]
        public int HizmetId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir veteriner seçiniz.")]
        public int VeterinerId { get; set; }

        [Required(ErrorMessage = "Tarih zorunludur.")]
        public DateOnly? Tarih { get; set; }

        [Required(ErrorMessage = "Saat zorunludur.")]
        public TimeOnly? Saat { get; set; }
    }
}