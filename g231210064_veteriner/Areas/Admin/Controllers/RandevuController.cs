using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class RandevuController : Controller
{
    private readonly RandevuService _randevuServisi;

    public RandevuController(RandevuService randevuServisi)
    {
        _randevuServisi = randevuServisi;
    }

    // GET: /Admin/Randevu  veya  /Admin/Randevu?durum=Bekliyor
    public async Task<IActionResult> Index(RandevuDurumu? durum)
    {
        ViewData["Durum"] = durum;
        return View(await _randevuServisi.RandevulariListeleAsync(null, durum));
    }

    // GET: /Admin/Randevu/Detay/5
    public async Task<IActionResult> Detay(int id)
    {
        var randevu = await _randevuServisi.RandevuGetirAsync(id, null);
        if (randevu == null) return NotFound();
        return View(randevu);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var sonuc = await _randevuServisi.DurumDegistirAsync(id, RandevuDurumu.Onaylandi, null);
        TempData[sonuc.Basarili ? "Mesaj" : "Hata"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        var sonuc = await _randevuServisi.DurumDegistirAsync(id, RandevuDurumu.Reddedildi, null);
        TempData[sonuc.Basarili ? "Mesaj" : "Hata"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Detay), new { id });
    }

    // GET: /Admin/Randevu/Sil/5
    public async Task<IActionResult> Sil(int id)
    {
        var randevu = await _randevuServisi.RandevuGetirAsync(id, null);
        if (randevu == null) return NotFound();
        return View(randevu);
    }

    // POST: /Admin/Randevu/Sil/5
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilmeOnaylama(int id)
    {
        var sonuc = await _randevuServisi.SilAsync(id);
        TempData[sonuc.Basarili ? "Mesaj" : "Hata"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Index));
    }
}