using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;
using g231210064_veteriner.ViewModels;

namespace g231210064_veteriner.Controllers
{
    [Authorize(Roles = "Uye")]
    public class RandevuController : Controller
    {
        private readonly RandevuService _randevuServisi;
        private readonly EvcilHayvanService _hayvanServisi;
        private readonly UserManager<ApplicationUser> _userManager;

        public RandevuController(RandevuService randevuServisi, EvcilHayvanService hayvanServisi,
                                 UserManager<ApplicationUser> userManager)
        {
            _randevuServisi = randevuServisi;
            _hayvanServisi = hayvanServisi;
            _userManager = userManager;
        }

        private string KullaniciId => _userManager.GetUserId(User)!;

        // GET: /Randevu  (Randevularım)
        public async Task<IActionResult> Index()
        {
            return View(await _randevuServisi.KullaniciRandevulariAsync(KullaniciId));
        }

        // GET: /Randevu/Detay/5
        public async Task<IActionResult> Detay(int id)
        {
            var randevu = await _randevuServisi.KullaniciRandevusuGetirAsync(id, KullaniciId);
            if (randevu == null) return NotFound();
            return View(randevu);
        }

        // GET: /Randevu/Al?HayvanId=1&HizmetId=2&Tarih=2026-12-20
        // Form GET ile gönderilir seçimler adrese eklenir uygun saatler listelenir
        public async Task<IActionResult> Al(RandevuAlViewModel model)
        {
            await ListeleriDoldur(model);

            if (model.HayvanId != null && model.HizmetId != null && model.Tarih != null)
            {
                //başkasının hayvanı için arama yapılamaz
                if (!await _hayvanServisi.HayvanKullanicininMiAsync(model.HayvanId.Value, KullaniciId))
                    return NotFound();

                if (model.Tarih < DateOnly.FromDateTime(DateTime.Today))
                {
                    ModelState.AddModelError(nameof(model.Tarih), "Geçmiş bir tarih seçilemez.");
                }
                else
                {
                    model.UygunSaatler = await _randevuServisi.UygunSaatleriGetirAsync(model.HizmetId.Value, model.Tarih.Value);
                    model.AramaYapildi = true;
                }
            }

            return View(model);
        }

        // POST: /Randevu/Olustur  (bir saat düğmesine basılınca)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(int hayvanId, int hizmetId, int veterinerId, DateOnly tarih, TimeOnly saat)
        {
            var sonuc = await _randevuServisi.RandevuOlusturAsync(KullaniciId, hayvanId, hizmetId, veterinerId, tarih, saat);

            if (sonuc.Basarili)
            {
                TempData["Mesaj"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Index));
            }

            //başarısızsa nedeni göster aynı aramaya geri dön
            TempData["Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Al), new { hayvanId, hizmetId, tarih = tarih.ToString("yyyy-MM-dd") });
        }

        // GET: /Randevu/Iptal/5
        public async Task<IActionResult> Iptal(int id)
        {
            var randevu = await _randevuServisi.KullaniciRandevusuGetirAsync(id, KullaniciId);
            if (randevu == null) return NotFound();
            return View(randevu);
        }

        // POST: /Randevu/Iptal/5
        [HttpPost, ActionName("Iptal")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalOnaylama(int id)
        {
            var sonuc = await _randevuServisi.IptalEtAsync(id, KullaniciId);
            TempData[sonuc.Basarili ? "Mesaj" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        private async Task ListeleriDoldur(RandevuAlViewModel model)
        {
            var hayvanlar = await _hayvanServisi.HayvanlariGetirAsync(KullaniciId);
            ViewData["HayvanId"] = new SelectList(hayvanlar, "HayvanId", "HayvanAdi", model.HayvanId);

            var hizmetler = await _randevuServisi.HizmetleriListeleAsync();
            ViewData["HizmetId"] = new SelectList(
                hizmetler.Select(h => new
                {
                    h.HizmetId,
                    Ad = $"{h.HizmetAdi} - {h.Klinik?.KlinikAdi} ({h.SureDakika} dk, {h.Ucret:N2} ₺)"
                }),
                "HizmetId", "Ad", model.HizmetId);
        }
    }
}