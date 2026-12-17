using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Controllers
{
    [Authorize(Roles = "Uye")]
    public class EvcilHayvanController : Controller
    {
        private readonly EvcilHayvanService _servis;
        private readonly UserManager<ApplicationUser> _userManager;

        public EvcilHayvanController(EvcilHayvanService servis, UserManager<ApplicationUser> userManager)
        {
            _servis = servis;
            _userManager = userManager;
        }

        // Giriş yapan kullanıcının Id'si (cookie'den, formdan değil)
        private string KullaniciId => _userManager.GetUserId(User)!;

        // GET: /EvcilHayvan
        public async Task<IActionResult> Index()
        {
            return View(await _servis.HayvanlariGetirAsync(KullaniciId));
        }

        // GET: /EvcilHayvan/Detay/5
        public async Task<IActionResult> Detay(int id)
        {
            var hayvan = await _servis.HayvanGetirAsync(id, KullaniciId);
            if (hayvan == null) return NotFound();
            return View(hayvan);
        }

        // GET: /EvcilHayvan/YeniHayvan
        public IActionResult YeniHayvan()
        {
            return View();
        }

        // POST: /EvcilHayvan/YeniHayvan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniHayvan([Bind("HayvanAdi,HayvanTuru,HayvanIrki,DogumTarihi,Kilo")] EvcilHayvan hayvan)
        {
            if (!ModelState.IsValid) return View(hayvan);

            await _servis.EkleAsync(hayvan, KullaniciId);
            TempData["Mesaj"] = $"{hayvan.HayvanAdi} kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /EvcilHayvan/Duzenle/5
        public async Task<IActionResult> Duzenle(int id)
        {
            var hayvan = await _servis.HayvanGetirAsync(id, KullaniciId);
            if (hayvan == null) return NotFound();
            return View(hayvan);
        }

        // POST: /EvcilHayvan/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, [Bind("HayvanId,HayvanAdi,HayvanTuru,HayvanIrki,DogumTarihi,Kilo")] EvcilHayvan hayvan)
        {
            if (id != hayvan.HayvanId) return NotFound();
            if (!ModelState.IsValid) return View(hayvan);

            bool basarili = await _servis.GuncelleAsync(hayvan, KullaniciId);
            if (!basarili) return NotFound();

            TempData["Mesaj"] = "Bilgiler güncellendi.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        // GET: /EvcilHayvan/Sil/5
        public async Task<IActionResult> Sil(int id)
        {
            var hayvan = await _servis.HayvanGetirAsync(id, KullaniciId);
            if (hayvan == null) return NotFound();
            return View(hayvan);
        }

        // POST: /EvcilHayvan/Sil/5
        [HttpPost, ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilmeOnaylama(int id)
        {
            string? hata = await _servis.SilAsync(id, KullaniciId);

            if (hata == null) TempData["Mesaj"] = "Kayıt silindi.";
            else TempData["Hata"] = hata;

            return RedirectToAction(nameof(Index));
        }
    }
}