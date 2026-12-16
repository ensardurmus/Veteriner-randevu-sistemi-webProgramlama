using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.Models;

namespace g231210064_veteriner.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class KlinikController : Controller
{
    private readonly ApplicationDbContext _context;

    public KlinikController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Klinik
    public async Task<IActionResult> Index()
    {
        return View(await _context.Klinikler.ToListAsync());
    }

    // GET: /Admin/Klinik/Details/5
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null) return NotFound();

        var klinik = await _context.Klinikler.FirstOrDefaultAsync(m => m.KlinikId == id);
        if (klinik == null) return NotFound();

        return View(klinik);
    }

    // GET: /Admin/Klinik/Create
    public IActionResult YeniKlinik()
    {
        return View();
    }

    // POST: /Admin/Klinik/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> YeniKlinik([Bind("KlinikAdi,Adres,Telefon,AcilisSaati,KapanisSaati")] Klinik klinik)
    {
        if (klinik.KapanisSaati <= klinik.AcilisSaati)
            ModelState.AddModelError(nameof(klinik.KapanisSaati), "Kapanış saati açılış saatinden sonra olmalıdır.");

        if (!ModelState.IsValid) return View(klinik);

        _context.Add(klinik);
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = "Klinik eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Klinik/Edit/5
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null) return NotFound();

        var klinik = await _context.Klinikler.FindAsync(id);
        if (klinik == null) return NotFound();

        return View(klinik);
    }

    // POST: /Admin/Klinik/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, [Bind("KlinikId,KlinikAdi,Adres,Telefon,AcilisSaati,KapanisSaati")] Klinik klinik)
    {
        if (id != klinik.KlinikId) return NotFound();

        if (klinik.KapanisSaati <= klinik.AcilisSaati)
            ModelState.AddModelError(nameof(klinik.KapanisSaati), "Kapanış saati açılış saatinden sonra olmalıdır.");

        if (!ModelState.IsValid) return View(klinik);

        try
        {
            _context.Update(klinik);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!KlinikExists(klinik.KlinikId)) return NotFound();
            throw;
        }

        TempData["Mesaj"] = "Klinik güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Klinik/Delete/5
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null) return NotFound();

        var klinik = await _context.Klinikler.FirstOrDefaultAsync(m => m.KlinikId == id);
        if (klinik == null) return NotFound();

        return View(klinik);
    }

    // POST: /Admin/Klinik/Delete/5
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilmeOnaylama(int id)
    {
        var klinik = await _context.Klinikler.FindAsync(id);
        if (klinik == null) return RedirectToAction(nameof(Index));

        try
        {
            _context.Klinikler.Remove(klinik);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Klinik silindi.";
        }
        catch (DbUpdateException)
        {
            TempData["Hata"] = "Bu kliniğe bağlı randevular olduğu için silinemez.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool KlinikExists(int id)
    {
        return _context.Klinikler.Any(e => e.KlinikId == id);
    }
}