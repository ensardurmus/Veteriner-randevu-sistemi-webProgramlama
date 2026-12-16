using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.Models;

namespace g231210064_veteriner.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class HizmetController : Controller
{
    private readonly ApplicationDbContext _context;

    public HizmetController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Hizmet
    public async Task<IActionResult> Index()
    {
        var hizmetler = await _context.Hizmetler
            .Include(h => h.Klinik)
            .OrderBy(h => h.Klinik!.KlinikAdi)
            .ThenBy(h => h.HizmetAdi)
            .ToListAsync();

        return View(hizmetler);
    }

    // GET: /Admin/Hizmet/Detay/5
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null) return NotFound();

        var hizmet = await _context.Hizmetler
            .Include(h => h.Klinik)
            .FirstOrDefaultAsync(h => h.HizmetId == id);
        if (hizmet == null) return NotFound();

        return View(hizmet);
    }

    // GET: /Admin/Hizmet/YeniHizmet
    public IActionResult YeniHizmet()
    {
        KlinikListesiDoldur();
        return View();
    }

    // POST: /Admin/Hizmet/YeniHizmet
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> YeniHizmet([Bind("HizmetAdi,SureDakika,Ucret,KlinikId")] Hizmet hizmet)
    {
        if (!ModelState.IsValid)
        {
            KlinikListesiDoldur(hizmet.KlinikId);
            return View(hizmet);
        }

        _context.Add(hizmet);
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = "Hizmet eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Hizmet/Duzenle/5
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null) return NotFound();

        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();

        KlinikListesiDoldur(hizmet.KlinikId);
        return View(hizmet);
    }

    // POST: /Admin/Hizmet/Duzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, [Bind("HizmetId,HizmetAdi,SureDakika,Ucret,KlinikId")] Hizmet hizmet)
    {
        if (id != hizmet.HizmetId) return NotFound();

        if (!ModelState.IsValid)
        {
            KlinikListesiDoldur(hizmet.KlinikId);
            return View(hizmet);
        }

        try
        {
            _context.Update(hizmet);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Hizmetler.Any(h => h.HizmetId == hizmet.HizmetId)) return NotFound();
            throw;
        }

        TempData["Mesaj"] = "Hizmet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Hizmet/Sil/5
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null) return NotFound();

        var hizmet = await _context.Hizmetler
            .Include(h => h.Klinik)
            .FirstOrDefaultAsync(h => h.HizmetId == id);
        if (hizmet == null) return NotFound();

        return View(hizmet);
    }

    // POST: /Admin/Hizmet/Sil/5
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilmeOnaylama(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet == null) return RedirectToAction(nameof(Index));

        try
        {
            _context.Hizmetler.Remove(hizmet);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Hizmet silindi.";
        }
        catch (DbUpdateException)
        {
            TempData["Hata"] = "Bu hizmete ait randevular olduğu için silinemez.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Açılır liste için klinikleri hazırlar
    private void KlinikListesiDoldur(int? seciliKlinikId = null)
    {
        ViewData["KlinikId"] = new SelectList(
            _context.Klinikler.OrderBy(k => k.KlinikAdi),
            "KlinikId",
            "KlinikAdi",
            seciliKlinikId);
    }
}