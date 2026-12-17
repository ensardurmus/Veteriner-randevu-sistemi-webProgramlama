using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Controllers
{
    [Authorize(Roles = "Veteriner")]
    public class VeterinerPaneliController : Controller
    {
        private readonly RandevuService _randevuServisi;
        private readonly EvcilHayvanService _hayvanServisi;
        private readonly UserManager<ApplicationUser> _userManager;

        public VeterinerPaneliController(RandevuService randevuServisi, EvcilHayvanService hayvanServisi,
                                         UserManager<ApplicationUser> userManager)
        {
            _randevuServisi = randevuServisi;
            _hayvanServisi = hayvanServisi;
            _userManager = userManager;
        }

        //giriş yapan kullanıcının veteriner kaydının Id'si
        private Task<int?> VeterinerIdAsync() =>
            _randevuServisi.VeterinerIdGetirAsync(_userManager.GetUserId(User)!);

        // GET: /VeterinerPaneli  veya  /VeterinerPaneli?durum=Bekliyor
        public async Task<IActionResult> Index(RandevuDurumu? durum)
        {
            var veterinerId = await VeterinerIdAsync();
            if (veterinerId == null) return Forbid();

            ViewData["Durum"] = durum;
            return View(await _randevuServisi.RandevulariListeleAsync(veterinerId, durum));
        }

        // GET: /VeterinerPaneli/Detay/5
        public async Task<IActionResult> Detay(int id)
        {
            var veterinerId = await VeterinerIdAsync();
            if (veterinerId == null) return Forbid();

            var randevu = await _randevuServisi.RandevuGetirAsync(id, veterinerId);
            if (randevu == null) return NotFound();
            return View(randevu);
        }

        // POST: /VeterinerPaneli/Onayla/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Onayla(int id)
        {
            return await DurumDegistir(id, RandevuDurumu.Onaylandi);
        }

        // POST: /VeterinerPaneli/Reddet/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reddet(int id)
        {
            return await DurumDegistir(id, RandevuDurumu.Reddedildi);
        }

        private async Task<IActionResult> DurumDegistir(int id, RandevuDurumu yeniDurum)
        {
            var veterinerId = await VeterinerIdAsync();
            if (veterinerId == null) return Forbid();

            var sonuc = await _randevuServisi.DurumDegistirAsync(id, yeniDurum, veterinerId);
            TempData[sonuc.Basarili ? "Mesaj" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id });
        }

        // POST: /VeterinerPaneli/MuayeneNotu/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MuayeneNotu(int id, string muayeneNotu)
        {
            var veterinerId = await VeterinerIdAsync();
            if (veterinerId == null) return Forbid();

            var sonuc = await _randevuServisi.MuayeneNotuKaydetAsync(id, muayeneNotu, veterinerId.Value);
            TempData[sonuc.Basarili ? "Mesaj" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id });
        }

        // GET: /VeterinerPaneli/AsiEkle?randevuId=5
        public async Task<IActionResult> AsiEkle(int randevuId)
        {
            var veterinerId = await VeterinerIdAsync();
            if (veterinerId == null) return Forbid();

            var randevu = await _randevuServisi.RandevuGetirAsync(randevuId, veterinerId);
            if (randevu == null) return NotFound();

            ViewData["RandevuId"] = randevuId;
            ViewData["HayvanAdi"] = randevu.EvcilHayvan?.HayvanAdi;
            return View(new AsiKaydi { YapildigiTarih = DateOnly.FromDateTime(DateTime.Today) });
        }

        // POST: /VeterinerPaneli/AsiEkle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiEkle(int randevuId, [Bind("AsiAdi,YapildigiTarih,SonrakiDozTarihi")] AsiKaydi asi)
        {
            var veterinerId = await VeterinerIdAsync();
            if (veterinerId == null) return Forbid();

            var randevu = await _randevuServisi.RandevuGetirAsync(randevuId, veterinerId);
            if (randevu == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["RandevuId"] = randevuId;
                ViewData["HayvanAdi"] = randevu.EvcilHayvan?.HayvanAdi;
                return View(asi);
            }

            //hayvan formdan değil, randevudan alınır: başka bir hayvana kayıt eklenemez
            asi.EvcilHayvanId = randevu.EvcilHayvanId;

            var sonuc = await _hayvanServisi.VeterinerAsiEkleAsync(asi, veterinerId.Value);
            TempData[sonuc.Basarili ? "Mesaj" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = randevuId });
        }
    }
}