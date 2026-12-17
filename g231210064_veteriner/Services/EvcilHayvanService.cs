using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.Models;
using g231210064_veteriner.DTOs;

namespace g231210064_veteriner.Services
{
    //evcil hayvan ve aşı işlemlerinin tek yeri.
    //mvc rest api ve mcp hepsi bu sınıfı kullanacak.
    //Her metot sahipId alır kullanıcı sadece kendi verisine erişebilir.
    public class EvcilHayvanService
    {
        private readonly ApplicationDbContext _context;

        public EvcilHayvanService(ApplicationDbContext context)
        {
            _context = context;
        }

        //evcil hayvan

        public Task<List<EvcilHayvan>> HayvanlariGetirAsync(string sahipId)
        {
            return _context.EvcilHayvanlar
                .Where(h => h.SahipId == sahipId)
                .OrderBy(h => h.HayvanAdi)
                .ToListAsync();
        }

        public Task<EvcilHayvan?> HayvanGetirAsync(int hayvanId, string sahipId)
        {
            return _context.EvcilHayvanlar
                .Include(h => h.AsiKayitlari)
                .FirstOrDefaultAsync(h => h.HayvanId == hayvanId && h.SahipId == sahipId);
        }

        public async Task EkleAsync(EvcilHayvan hayvan, string sahipId)
        {
            hayvan.SahipId = sahipId;   // sahip her zaman giriş yapan kullanıcı
            _context.EvcilHayvanlar.Add(hayvan);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> GuncelleAsync(EvcilHayvan guncel, string sahipId)
        {
            var mevcut = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.HayvanId == guncel.HayvanId && h.SahipId == sahipId);
            if (mevcut == null) return false;

            mevcut.HayvanAdi = guncel.HayvanAdi;
            mevcut.HayvanTuru = guncel.HayvanTuru;
            mevcut.HayvanIrki = guncel.HayvanIrki;
            mevcut.DogumTarihi = guncel.DogumTarihi;
            mevcut.Kilo = guncel.Kilo;

            await _context.SaveChangesAsync();
            return true;
        }

        //Dönüş null = başarılı, metin = hata mesajı
        public async Task<string?> SilAsync(int hayvanId, string sahipId)
        {
            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.HayvanId == hayvanId && h.SahipId == sahipId);
            if (hayvan == null) return "Hayvan bulunamadı.";

            bool randevusuVar = await _context.Randevular.AnyAsync(r => r.EvcilHayvanId == hayvanId);
            if (randevusuVar) return "Randevusu olan bir hayvan silinemez.";

            _context.EvcilHayvanlar.Remove(hayvan);   //aşı kayıtları cascade ile silinir
            await _context.SaveChangesAsync();
            return null;
        }

        //aşı kayıtları

        public Task<AsiKaydi?> AsiGetirAsync(int asiId, string sahipId)
        {
            return _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.AsiKaydiId == asiId && a.EvcilHayvan!.SahipId == sahipId);
        }

        public Task<bool> HayvanKullanicininMiAsync(int hayvanId, string sahipId)
        {
            return _context.EvcilHayvanlar.AnyAsync(h => h.HayvanId == hayvanId && h.SahipId == sahipId);
        }

        public async Task<bool> AsiEkleAsync(AsiKaydi asi, string sahipId)
        {
            if (!await HayvanKullanicininMiAsync(asi.EvcilHayvanId, sahipId)) return false;

            _context.AsiKayitlari.Add(asi);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AsiGuncelleAsync(AsiKaydi guncel, string sahipId)
        {
            var mevcut = await AsiGetirAsync(guncel.AsiKaydiId, sahipId);
            if (mevcut == null || mevcut.VeterinerId != null) return false;

            mevcut.AsiAdi = guncel.AsiAdi;
            mevcut.YapildigiTarih = guncel.YapildigiTarih;
            mevcut.SonrakiDozTarihi = guncel.SonrakiDozTarihi;

            await _context.SaveChangesAsync();
            return true;
        }

        // Dönüş: silinen aşının hayvan Id'si (yönlendirme için), bulunamazsa null
        public async Task<int?> AsiSilAsync(int asiId, string sahipId)
        {
            var asi = await AsiGetirAsync(asiId, sahipId);
            if (asi == null || asi.VeterinerId != null) return null;

            int hayvanId = asi.EvcilHayvanId;
            _context.AsiKayitlari.Remove(asi);
            await _context.SaveChangesAsync();
            return hayvanId;
        }

        //veteriner aşı kaydı ekler: sadece kendisiyle (reddedilmemiş) randevusu olan hayvana
        public async Task<IslemSonucu> VeterinerAsiEkleAsync(AsiKaydi asi, int veterinerId)
        {
            bool randevusuVar = await _context.Randevular.AnyAsync(r =>
                r.EvcilHayvanId == asi.EvcilHayvanId &&
                r.VeterinerId == veterinerId &&
                r.Durum != RandevuDurumu.Reddedildi);

            if (!randevusuVar)
                return new IslemSonucu(false, "Yalnızca randevusu olduğunuz hayvanlara aşı kaydı ekleyebilirsiniz.");

            asi.VeterinerId = veterinerId;   // kaydı veterinerin girdiği bilinsin
            _context.AsiKayitlari.Add(asi);
            await _context.SaveChangesAsync();
            return new IslemSonucu(true, "Aşı kaydı eklendi.");
        }

        //aşı takvimi api ve mcp aşı takvimi

        public async Task<AsiTakvimiDto?> AsiTakvimiGetirAsync(int hayvanId, string sahipId)
        {
            var hayvan = await _context.EvcilHayvanlar
                .Include(h => h.AsiKayitlari).ThenInclude(a => a.Veteriner)
                .FirstOrDefaultAsync(h => h.HayvanId == hayvanId && h.SahipId == sahipId);

            return hayvan == null ? null : AsiTakvimiOlustur(hayvan);
        }

        // Hayvan adıyla arama: "Pamuk'un bir sonraki aşısı ne zaman?" sorusu için
        public async Task<AsiTakvimiDto?> AsiTakvimiGetirAsync(string hayvanAdi, string sahipId)
        {
            string arananAd = hayvanAdi.Trim().ToLower();

            var hayvan = await _context.EvcilHayvanlar
                .Include(h => h.AsiKayitlari).ThenInclude(a => a.Veteriner)
                .FirstOrDefaultAsync(h => h.SahipId == sahipId && h.HayvanAdi.ToLower() == arananAd);

            return hayvan == null ? null : AsiTakvimiOlustur(hayvan);
        }

        private static AsiTakvimiDto AsiTakvimiOlustur(EvcilHayvan hayvan)
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);

            var gecmis = hayvan.AsiKayitlari
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => new AsiDto(
                    a.AsiKaydiId, a.AsiAdi, a.YapildigiTarih, a.SonrakiDozTarihi,
                    a.Veteriner?.VeterinerAdi ?? "Sahip beyanı"))
                .ToList();

            // Her aşı türü için en son yapılan kaydın sonraki doz tarihi
            var yaklasan = hayvan.AsiKayitlari
                .GroupBy(a => a.AsiAdi.Trim().ToLower())
                .Select(g => g.OrderByDescending(a => a.YapildigiTarih).First())
                .Where(a => a.SonrakiDozTarihi != null)
                .Select(a => new YaklasanAsiDto(
                    a.AsiAdi,
                    a.SonrakiDozTarihi!.Value,
                    a.SonrakiDozTarihi.Value.DayNumber - bugun.DayNumber,
                    a.SonrakiDozTarihi.Value < bugun))
                .OrderBy(y => y.Tarih)
                .ToList();

            return new AsiTakvimiDto(hayvan.HayvanId, hayvan.HayvanAdi, gecmis, yaklasan);
        }


        public Task<EvcilHayvan?> HayvanAdiylaGetirAsync(string hayvanAdi, string sahipId)
        {
            string arananAd = hayvanAdi.Trim().ToLower();
            return _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h => h.SahipId == sahipId && h.HayvanAdi.ToLower() == arananAd);
        }

    }
}