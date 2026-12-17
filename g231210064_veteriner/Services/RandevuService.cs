using System.Globalization;
using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.Models;

namespace g231210064_veteriner.Services
{
    //işlem sonucu başarılı mı kullanıcıya gösterilecek mesaj ve varsa oluşan kaydın idsi
    public record IslemSonucu(bool Basarili, string Mesaj, int? Id = null);

    //uygun saat listesindeki bir seçenek
    public record UygunSaat(int VeterinerId, string VeterinerAdi, TimeOnly Saat);

    //Randevu iş kurallarının tek yeri mvc rest api ve mcp bu sınıfı kullanır.
    public class RandevuService
    {
        private const int AdimDakika = 15;   //uygun saatler 15 dakikalık adımlarla listelenir
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        private readonly ApplicationDbContext _context;

        public RandevuService(ApplicationDbContext context)
        {
            _context = context;
        }

        //yardımcılar

        //saati gün başından itibaren dakikaya çevirir karşılaştırmalar tam sayıyla yapılır
        private static int Dakika(TimeOnly saat) => saat.Hour * 60 + saat.Minute;

        private static string SaatYaz(int dakika) => $"{dakika / 60:00}:{dakika % 60:00}";

        //iki aralık çakışıyor mu 
        private static bool Cakisir(int bas1, int bit1, int bas2, int bit2) => bas1 < bit2 && bas2 < bit1;

        private static bool GecmisteMi(DateOnly tarih, TimeOnly saat)
        {
            var simdi = DateTime.Now;
            var bugun = DateOnly.FromDateTime(simdi);
            return tarih < bugun || (tarih == bugun && saat <= TimeOnly.FromDateTime(simdi));
        }

        //uygun saatler mcp uygun saatler

        public async Task<List<UygunSaat>> UygunSaatleriGetirAsync(int hizmetId, DateOnly tarih)
        {
            var sonuc = new List<UygunSaat>();

            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null) return sonuc;

            var gun = tarih.DayOfWeek;

            //bu hizmeti veren veterinerler ve o günkü çalışma aralıkları
            var veterinerler = await _context.Veterinerler
                .Where(v => v.VeterinerHizmetleri.Any(vh => vh.HizmetId == hizmetId))
                .Include(v => v.Musaitlikler.Where(m => m.Gun == gun))
                .ToListAsync();

            var veterinerIdler = veterinerler.Select(v => v.VeterinerId).ToList();

            //o günkü aktif (reddedilmemiş) randevular
            var randevular = await _context.Randevular
                .Where(r => veterinerIdler.Contains(r.VeterinerId)
                         && r.Tarih == tarih
                         && r.Durum != RandevuDurumu.Reddedildi)
                .ToListAsync();

            foreach (var veteriner in veterinerler)
            {
                var vetRandevulari = randevular.Where(r => r.VeterinerId == veteriner.VeterinerId).ToList();

                foreach (var aralik in veteriner.Musaitlikler)
                {
                    int aralikBas = Dakika(aralik.BaslangicSaati);
                    int aralikBit = Dakika(aralik.BitisSaati);

                    //aday başlangıç saatlerini dene hizmet süresi aralığa sığmalı
                    for (int bas = aralikBas; bas + hizmet.SureDakika <= aralikBit; bas += AdimDakika)
                    {
                        int bit = bas + hizmet.SureDakika;
                        var adaySaat = new TimeOnly(bas / 60, bas % 60);

                        if (GecmisteMi(tarih, adaySaat)) continue;

                        bool dolu = vetRandevulari.Any(r =>
                            Cakisir(bas, bit, Dakika(r.BaslangicSaati), Dakika(r.BaslangicSaati) + r.SureDakika));

                        if (!dolu)
                            sonuc.Add(new UygunSaat(veteriner.VeterinerId, veteriner.VeterinerAdi, adaySaat));
                    }
                }
            }

            return sonuc.OrderBy(s => s.Saat).ThenBy(s => s.VeterinerAdi).ToList();
        }

        //randevu oluşturma 

        public async Task<IslemSonucu> RandevuOlusturAsync(
            string sahipId, int hayvanId, int hizmetId, int veterinerId, DateOnly tarih, TimeOnly saat)
        {
            //hayvan bu kullanıcının mı
            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.HayvanId == hayvanId && h.SahipId == sahipId);
            if (hayvan == null)
                return new IslemSonucu(false, "Seçilen hayvan bulunamadı.");

            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null)
                return new IslemSonucu(false, "Seçilen hizmet bulunamadı.");

            var veteriner = await _context.Veterinerler
                .Include(v => v.Musaitlikler)
                .FirstOrDefaultAsync(v => v.VeterinerId == veterinerId);
            if (veteriner == null)
                return new IslemSonucu(false, "Seçilen veteriner bulunamadı.");

            //veteriner bu hizmeti veriyor mu
            bool hizmetiVeriyor = await _context.VeterinerHizmetleri
                .AnyAsync(vh => vh.VeterinerId == veterinerId && vh.HizmetId == hizmetId);
            if (!hizmetiVeriyor)
                return new IslemSonucu(false, $"{veteriner.VeterinerAdi} '{hizmet.HizmetAdi}' hizmetini vermiyor.");

            //geçmiş zaman olamaz
            if (GecmisteMi(tarih, saat))
                return new IslemSonucu(false, "Geçmiş bir tarih veya saate randevu alınamaz.");

            int bas = Dakika(saat);
            int bit = bas + hizmet.SureDakika;   // hizmet süresi çakışma hesabına dahil

            //veterinerin çalışma saatleri içinde mi
            var gunAraliklari = veteriner.Musaitlikler
                .Where(m => m.Gun == tarih.DayOfWeek)
                .OrderBy(m => m.BaslangicSaati)
                .ToList();

            string gunAdi = Tr.DateTimeFormat.GetDayName(tarih.DayOfWeek);

            if (!gunAraliklari.Any())
                return new IslemSonucu(false, $"{veteriner.VeterinerAdi} {gunAdi} günleri çalışmıyor.");

            bool sigiyor = gunAraliklari.Any(m => bas >= Dakika(m.BaslangicSaati) && bit <= Dakika(m.BitisSaati));
            if (!sigiyor)
            {
                string saatler = string.Join(", ", gunAraliklari.Select(m =>
                    $"{m.BaslangicSaati:HH\\:mm}-{m.BitisSaati:HH\\:mm}"));
                return new IslemSonucu(false,
                    $"Seçilen saat ve hizmet süresi ({hizmet.SureDakika} dk), {veteriner.VeterinerAdi} için {gunAdi} çalışma saatlerine sığmıyor. Çalışma saatleri: {saatler}.");
            }

            //5 ve 6. veterinerin veya hayvanın çakışan randevusu var mı?
            var gunRandevulari = await _context.Randevular
                .Where(r => r.Tarih == tarih
                         && r.Durum != RandevuDurumu.Reddedildi
                         && (r.VeterinerId == veterinerId || r.EvcilHayvanId == hayvanId))
                .ToListAsync();

            var vetCakisma = gunRandevulari.FirstOrDefault(r => r.VeterinerId == veterinerId &&
                Cakisir(bas, bit, Dakika(r.BaslangicSaati), Dakika(r.BaslangicSaati) + r.SureDakika));
            if (vetCakisma != null)
            {
                int cBas = Dakika(vetCakisma.BaslangicSaati);
                return new IslemSonucu(false,
                    $"{veteriner.VeterinerAdi}'in {SaatYaz(cBas)}-{SaatYaz(cBas + vetCakisma.SureDakika)} arasında başka bir randevusu var.");
            }

            var hayvanCakisma = gunRandevulari.FirstOrDefault(r => r.EvcilHayvanId == hayvanId &&
                Cakisir(bas, bit, Dakika(r.BaslangicSaati), Dakika(r.BaslangicSaati) + r.SureDakika));
            if (hayvanCakisma != null)
            {
                int cBas = Dakika(hayvanCakisma.BaslangicSaati);
                return new IslemSonucu(false,
                    $"{hayvan.HayvanAdi} için {SaatYaz(cBas)}-{SaatYaz(cBas + hayvanCakisma.SureDakika)} arasında zaten bir randevu var.");
            }

            //tüm kurallar geçti süre ve ücret hizmetten kopyalanarak "Bekliyor" olarak kaydedilir
            var randevu = new Randevu
            {
                EvcilHayvanId = hayvanId,
                HizmetId = hizmetId,
                VeterinerId = veterinerId,
                Tarih = tarih,
                BaslangicSaati = saat,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor,
                OlusturmaTarihi = DateTime.UtcNow
            };

            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();

            return new IslemSonucu(true,
                $"Randevu oluşturuldu ve onay bekliyor: {tarih:dd.MM.yyyy} {saat:HH\\:mm}, {veteriner.VeterinerAdi}, {hizmet.HizmetAdi}.",
                randevu.RandevuId);
        }

        public Task<Hizmet?> HizmetGetirAsync(int hizmetId)
        {
            return _context.Hizmetler.Include(h => h.Klinik).FirstOrDefaultAsync(h => h.HizmetId == hizmetId);
        }



        //üye işlemleri

        // Randevu formundaki hizmet listesi
        public Task<List<Hizmet>> HizmetleriListeleAsync()
        {
            return _context.Hizmetler
                .Include(h => h.Klinik)
                .OrderBy(h => h.Klinik!.KlinikAdi).ThenBy(h => h.HizmetAdi)
                .ToListAsync();
        }

        public Task<List<Randevu>> KullaniciRandevulariAsync(string sahipId)
        {
            return _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner).ThenInclude(v => v!.Klinik)
                .Where(r => r.EvcilHayvan!.SahipId == sahipId)
                .OrderByDescending(r => r.Tarih).ThenByDescending(r => r.BaslangicSaati)
                .ToListAsync();
        }

        public Task<Randevu?> KullaniciRandevusuGetirAsync(int randevuId, string sahipId)
        {
            return _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner).ThenInclude(v => v!.Klinik)
                .FirstOrDefaultAsync(r => r.RandevuId == randevuId && r.EvcilHayvan!.SahipId == sahipId);
        }

        public async Task<IslemSonucu> IptalEtAsync(int randevuId, string sahipId)
        {
            var randevu = await KullaniciRandevusuGetirAsync(randevuId, sahipId);
            if (randevu == null)
                return new IslemSonucu(false, "Randevu bulunamadı.");

            if (randevu.Durum != RandevuDurumu.Bekliyor)
                return new IslemSonucu(false, "Yalnızca onay bekleyen randevular iptal edilebilir.");

            _context.Randevular.Remove(randevu);
            await _context.SaveChangesAsync();
            return new IslemSonucu(true, "Randevu iptal edildi.");
        }

        //veteriner ve admin işlemleri

        //giriş yapan kullanıcının veteriner kaydı yoksa null
        public Task<int?> VeterinerIdGetirAsync(string kullaniciId)
        {
            return _context.Veterinerler
                .Where(v => v.UserId == kullaniciId)
                .Select(v => (int?)v.VeterinerId)
                .FirstOrDefaultAsync();
        }

        // veterinerId null ise tüm randevular (admin), doluysa sadece o veterinerinkiler
        // durum doluysa sadece o durumdakiler
        public Task<List<Randevu>> RandevulariListeleAsync(int? veterinerId, RandevuDurumu? durum = null)
        {
            var sorgu = _context.Randevular
                .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .AsQueryable();

            if (veterinerId != null)
                sorgu = sorgu.Where(r => r.VeterinerId == veterinerId);

            if (durum != null)
                sorgu = sorgu.Where(r => r.Durum == durum);

            return sorgu
                .OrderByDescending(r => r.Tarih).ThenBy(r => r.BaslangicSaati)
                .ToListAsync();
        }
        public Task<Randevu?> RandevuGetirAsync(int randevuId, int? veterinerId)
        {
            return _context.Randevular
                .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
                .Include(r => r.EvcilHayvan).ThenInclude(h => h!.AsiKayitlari)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.RandevuId == randevuId
                                       && (veterinerId == null || r.VeterinerId == veterinerId));
        }

        // Onay / ret. veterinerId null = admin (her randevu), dolu = sadece kendi randevusu
        public async Task<IslemSonucu> DurumDegistirAsync(int randevuId, RandevuDurumu yeniDurum, int? veterinerId)
        {
            if (yeniDurum != RandevuDurumu.Onaylandi && yeniDurum != RandevuDurumu.Reddedildi)
                return new IslemSonucu(false, "Geçersiz işlem.");

            var randevu = await RandevuGetirAsync(randevuId, veterinerId);
            if (randevu == null)
                return new IslemSonucu(false, "Randevu bulunamadı.");

            if (randevu.Durum != RandevuDurumu.Bekliyor)
                return new IslemSonucu(false, "Yalnızca onay bekleyen randevular onaylanabilir veya reddedilebilir.");

            randevu.Durum = yeniDurum;
            await _context.SaveChangesAsync();

            return new IslemSonucu(true,
                yeniDurum == RandevuDurumu.Onaylandi ? "Randevu onaylandı." : "Randevu reddedildi.");
        }

        // Muayene notu: sadece randevunun kendi veterineri, onaylanmış ve saati gelmiş randevuya girer
        public async Task<IslemSonucu> MuayeneNotuKaydetAsync(int randevuId, string not, int veterinerId)
        {
            var randevu = await RandevuGetirAsync(randevuId, veterinerId);
            if (randevu == null)
                return new IslemSonucu(false, "Randevu bulunamadı.");

            if (randevu.Durum != RandevuDurumu.Onaylandi && randevu.Durum != RandevuDurumu.Tamamlandi)
                return new IslemSonucu(false, "Muayene notu yalnızca onaylanmış randevulara girilebilir.");

            if (!GecmisteMi(randevu.Tarih, randevu.BaslangicSaati))
                return new IslemSonucu(false, "Randevu saati gelmeden muayene notu girilemez.");

            if (string.IsNullOrWhiteSpace(not))
                return new IslemSonucu(false, "Muayene notu boş olamaz.");

            randevu.MuayeneNotu = not.Trim();
            randevu.Durum = RandevuDurumu.Tamamlandi;
            await _context.SaveChangesAsync();

            return new IslemSonucu(true, "Muayene notu kaydedildi, randevu tamamlandı.");
        }

        // Admin: randevu silme
        public async Task<IslemSonucu> SilAsync(int randevuId)
        {
            var randevu = await _context.Randevular.FindAsync(randevuId);
            if (randevu == null)
                return new IslemSonucu(false, "Randevu bulunamadı.");

            _context.Randevular.Remove(randevu);
            await _context.SaveChangesAsync();
            return new IslemSonucu(true, "Randevu silindi.");
        }
    }
}