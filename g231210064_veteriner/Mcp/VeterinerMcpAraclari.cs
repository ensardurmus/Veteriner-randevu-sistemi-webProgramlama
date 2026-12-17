using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using ModelContextProtocol.Server;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Mcp
{
    // Yapay zekâ asistanının çağırabileceği araçlar.
    // Hiçbir iş kuralı burada yazılmaz: hepsi MVC ve REST API'nin kullandığı servislerden gelir.
    [McpServerToolType]
    public class VeterinerMcpAraclari
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe karakterler bozulmasın
        };

        private static string Json(object veri) => JsonSerializer.Serialize(veri, JsonAyarlari);

        // MCP anahtarıyla doğrulanan kullanıcının Id'si
        private static string? KullaniciId(IHttpContextAccessor erisim) =>
            erisim.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

        [McpServerTool(Name = "hizmetleri_listele")]
        [Description("Kliniklerin sunduğu hizmetleri Id, süre ve ücretleriyle listeler. Randevu için hizmetId bulmakta kullanılır.")]
        public static async Task<string> HizmetleriListele(RandevuService randevuServisi)
        {
            var hizmetler = await randevuServisi.HizmetleriListeleAsync();

            return Json(hizmetler.Select(h => new
            {
                h.HizmetId,
                h.HizmetAdi,
                Klinik = h.Klinik?.KlinikAdi,
                h.SureDakika,
                h.Ucret
            }));
        }

        [McpServerTool(Name = "hayvanlarim")]
        [Description("Kullanıcının kayıtlı evcil hayvanlarını listeler.")]
        public static async Task<string> Hayvanlarim(EvcilHayvanService hayvanServisi, IHttpContextAccessor erisim)
        {
            var kullaniciId = KullaniciId(erisim);
            if (kullaniciId == null) return "Kimlik doğrulanamadı.";

            var hayvanlar = await hayvanServisi.HayvanlariGetirAsync(kullaniciId);
            if (!hayvanlar.Any()) return "Kayıtlı hayvanınız yok.";

            return Json(hayvanlar.Select(h => new
            {
                h.HayvanId,
                h.HayvanAdi,
                h.HayvanTuru,
                h.HayvanIrki,
                DogumTarihi = h.DogumTarihi.ToString("yyyy-MM-dd")
            }));
        }

        [McpServerTool(Name = "uygun_saatler")]
        [Description("Belirli bir tarihte, seçilen hizmet için boş olan veteriner hekimleri ve saatleri listeler.")]
        public static async Task<string> UygunSaatler(
            RandevuService randevuServisi,
            [Description("Hizmetin Id'si (hizmetleri_listele aracıyla bulunabilir)")] int hizmetId,
            [Description("Tarih, yyyy-MM-dd biçiminde (örnek: 2026-12-21)")] string tarih)
        {
            if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
                return "Tarih yyyy-MM-dd biçiminde olmalıdır.";

            if (gun < DateOnly.FromDateTime(DateTime.Today))
                return "Geçmiş bir tarih için sorgu yapılamaz.";

            var hizmet = await randevuServisi.HizmetGetirAsync(hizmetId);
            if (hizmet == null) return "Hizmet bulunamadı.";

            var saatler = await randevuServisi.UygunSaatleriGetirAsync(hizmetId, gun);
            if (!saatler.Any())
                return $"{gun:dd.MM.yyyy} tarihinde '{hizmet.HizmetAdi}' hizmeti için uygun saat bulunamadı.";

            return Json(new
            {
                Hizmet = hizmet.HizmetAdi,
                hizmet.SureDakika,
                Tarih = gun.ToString("yyyy-MM-dd"),
                Veterinerler = saatler
                    .GroupBy(s => new { s.VeterinerId, s.VeterinerAdi })
                    .Select(g => new
                    {
                        g.Key.VeterinerId,
                        g.Key.VeterinerAdi,
                        Saatler = g.Select(s => s.Saat.ToString("HH:mm"))
                    })
            });
        }

        [McpServerTool(Name = "asi_takvimi")]
        [Description("Evcil hayvanın geçmiş aşılarını ve yaklaşan aşı tarihlerini döner.")]
        public static async Task<string> AsiTakvimi(
            EvcilHayvanService hayvanServisi,
            IHttpContextAccessor erisim,
            [Description("Hayvanın adı (örnek: Pamuk)")] string hayvanAdi)
        {
            var kullaniciId = KullaniciId(erisim);
            if (kullaniciId == null) return "Kimlik doğrulanamadı.";

            var takvim = await hayvanServisi.AsiTakvimiGetirAsync(hayvanAdi, kullaniciId);
            if (takvim == null) return $"'{hayvanAdi}' adında bir hayvanınız bulunamadı.";

            return Json(takvim);
        }

        [McpServerTool(Name = "randevu_olustur")]
        [Description("\"Bekliyor\" durumunda randevu oluşturur. Saat uygun değilse veya çakışma varsa nedenini açıklar.")]
        public static async Task<string> RandevuOlustur(
            RandevuService randevuServisi,
            EvcilHayvanService hayvanServisi,
            IHttpContextAccessor erisim,
            [Description("Hayvanın adı")] string hayvanAdi,
            [Description("Hizmetin Id'si")] int hizmetId,
            [Description("Veterinerin Id'si (uygun_saatler aracından)")] int veterinerId,
            [Description("Tarih, yyyy-MM-dd biçiminde")] string tarih,
            [Description("Saat, HH:mm biçiminde (örnek: 10:30)")] string saat)
        {
            var kullaniciId = KullaniciId(erisim);
            if (kullaniciId == null) return "Kimlik doğrulanamadı.";

            if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
                return "Tarih yyyy-MM-dd biçiminde olmalıdır.";

            if (!TimeOnly.TryParseExact(saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var zaman))
                return "Saat HH:mm biçiminde olmalıdır.";

            var hayvan = await hayvanServisi.HayvanAdiylaGetirAsync(hayvanAdi, kullaniciId);
            if (hayvan == null) return $"'{hayvanAdi}' adında bir hayvanınız bulunamadı.";

            //tüm kurallar (müsaitlik, hizmet süresi, çakışma) MVC'deki ile aynı servis metodunda
            var sonuc = await randevuServisi.RandevuOlusturAsync(
                kullaniciId, hayvan.HayvanId, hizmetId, veterinerId, gun, zaman);

            return sonuc.Basarili
                ? $"BAŞARILI: {sonuc.Mesaj} (Randevu no: {sonuc.Id})"
                : $"OLUŞTURULAMADI: {sonuc.Mesaj}";
        }
    }
}