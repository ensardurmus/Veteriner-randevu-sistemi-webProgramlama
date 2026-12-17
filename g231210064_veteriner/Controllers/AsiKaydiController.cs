using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Controllers
{
    [Authorize(Roles = "Uye")]
    public class AsiKaydiController : Controller
    {
        private readonly EvcilHayvanService _servis;
        private readonly UserManager<ApplicationUser> _userManager;

        public AsiKaydiController(EvcilHayvanService servis, UserManager<ApplicationUser> userManager)
        {
            _servis = servis;
            _userManager = userManager;
        }

        private string KullaniciId => _userManager.GetUserId(User)!;

        // GET: /AsiKaydi/YeniAsi?hayvanId=5
        public async Task<IActionResult> YeniAsi(int hayvanId)
        {
            if (!await _servis.HayvanKullanicininMiAsync(hayvanId, KullaniciId)) return NotFound();

            var asi = new AsiKaydi
            {
                EvcilHayvanId = hayvanId,
                YapildigiTarih = DateOnly.FromDateTime(DateTime.Today)
            };
            return View(asi);
        }

        // POST: /AsiKaydi/YeniAsi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniAsi([Bind("EvcilHayvanId,AsiAdi,YapildigiTarih,SonrakiDozTarihi")] AsiKaydi asi)
        {
            if (!ModelState.IsValid) return View(asi);

            if (!await _servis.AsiEkleAsync(asi, KullaniciId)) return NotFound();

            TempData["Mesaj"] = "Aşı kaydı eklendi.";
            return RedirectToAction("Detay", "EvcilHayvan", new { id = asi.EvcilHayvanId });
        }

        // GET: /AsiKaydi/Duzenle/5
        public async Task<IActionResult> Duzenle(int id)
        {
            var asi = await _servis.AsiGetirAsync(id, KullaniciId);
            if (asi == null) return NotFound();
            return View(asi);
        }

        // POST: /AsiKaydi/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, [Bind("AsiKaydiId,EvcilHayvanId,AsiAdi,YapildigiTarih,SonrakiDozTarihi")] AsiKaydi asi)
        {
            if (id != asi.AsiKaydiId) return NotFound();
            if (!ModelState.IsValid) return View(asi);

            if (!await _servis.AsiGuncelleAsync(asi, KullaniciId)) return NotFound();

            TempData["Mesaj"] = "Aşı kaydı güncellendi.";
            return RedirectToAction("Detay", "EvcilHayvan", new { id = asi.EvcilHayvanId });
        }

        // GET: /AsiKaydi/Sil/5
        public async Task<IActionResult> Sil(int id)
        {
            var asi = await _servis.AsiGetirAsync(id, KullaniciId);
            if (asi == null) return NotFound();
            return View(asi);
        }

        // POST: /AsiKaydi/Sil/5
        [HttpPost, ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilmeOnaylama(int id)
        {
            int? hayvanId = await _servis.AsiSilAsync(id, KullaniciId);
            if (hayvanId == null) return NotFound();

            TempData["Mesaj"] = "Aşı kaydı silindi.";
            return RedirectToAction("Detay", "EvcilHayvan", new { id = hayvanId });
        }
    }
}