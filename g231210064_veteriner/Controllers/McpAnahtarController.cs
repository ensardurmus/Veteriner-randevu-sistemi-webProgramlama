using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.Mcp;
using g231210064_veteriner.Models;

namespace g231210064_veteriner.Controllers
{
    [Authorize(Roles = "Uye")]
    public class McpAnahtarController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public McpAnahtarController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: /McpAnahtar
        public async Task<IActionResult> Index()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            ViewData["AnahtarVar"] = !string.IsNullOrEmpty(kullanici?.McpAnahtarHash);
            ViewData["McpAdresi"] = $"{Request.Scheme}://{Request.Host}/mcp";
            return View();
        }

        // POST: /McpAnahtar/Olustur  (eski anahtar varsa geçersiz olur)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null) return NotFound();

            string anahtar = McpAnahtarYardimcisi.Uret();
            kullanici.McpAnahtarHash = McpAnahtarYardimcisi.Ozetle(anahtar);
            await _userManager.UpdateAsync(kullanici);

            TempData["YeniAnahtar"] = anahtar;   // sadece bir kez gösterilir
            return RedirectToAction(nameof(Index));
        }

        // POST: /McpAnahtar/Iptal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Iptal()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null) return NotFound();

            kullanici.McpAnahtarHash = null;
            await _userManager.UpdateAsync(kullanici);

            TempData["Mesaj"] = "MCP anahtarı iptal edildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}