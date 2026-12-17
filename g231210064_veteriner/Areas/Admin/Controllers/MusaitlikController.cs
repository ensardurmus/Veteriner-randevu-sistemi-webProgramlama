using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.Models;

namespace g231210064_veteriner.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class MusaitlikController : Controller
{
    private readonly ApplicationDbContext _context;

    public MusaitlikController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Musaitlik  veya  /Admin/Musaitlik?veterinerId=3
    public async Task<IActionResult> Index(int? veterinerId)
    {
        var sorgu = _context.Musaitlikler
            .Include(m => m.Veteriner).ThenInclude(v => v!.Klinik)
            .AsQueryable();

        if (veterinerId != null)
            sorgu = sorgu.Where(m => m.VeterinerId == veterinerId);

        var liste = await sorgu.ToListAsync();

        // Pazartesi ilk gün olacak şekilde sırala (DayOfWeek'te Pazar = 0)
        liste = liste
            .OrderBy(m => m.Veteriner!.VeterinerAdi)
            .ThenBy(m => ((int)m.Gun + 6) % 7)
            .ThenBy(m => m.BaslangicSaati)
            .ToList();

        await VeterinerListesiDoldur(veterinerId);
        ViewData["SeciliVeterinerId"] = veterinerId;
        return View(liste);
    }

    // GET: /Admin/Musaitlik/YeniMusaitlik
    public async Task<IActionResult> YeniMusaitlik(int? veterinerId)
    {
        await ListeleriDoldur(veterinerId);
        var model = new Musaitlik
        {
            VeterinerId = veterinerId ?? 0,
            Gun = DayOfWeek.Monday,
            BaslangicSaati = new TimeOnly(9, 0),
            BitisSaati = new TimeOnly(17, 0)
        };
        return View(model);
    }

    // POST: /Admin/Musaitlik/YeniMusaitlik
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> YeniMusaitlik([Bind("VeterinerId,Gun,BaslangicSaati,BitisSaati")] Musaitlik musaitlik)
    {
        await KurallariKontrolEt(musaitlik);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(musaitlik.VeterinerId);
            return View(musaitlik);
        }

        _context.Add(musaitlik);
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = "Çalışma saati eklendi.";
        return RedirectToAction(nameof(Index), new { veterinerId = musaitlik.VeterinerId });
    }

    // GET: /Admin/Musaitlik/Duzenle/5
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null) return NotFound();

        var musaitlik = await _context.Musaitlikler.FindAsync(id);
        if (musaitlik == null) return NotFound();

        await ListeleriDoldur(musaitlik.VeterinerId);
        return View(musaitlik);
    }

    // POST: /Admin/Musaitlik/Duzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, [Bind("MusaitlikId,VeterinerId,Gun,BaslangicSaati,BitisSaati")] Musaitlik musaitlik)
    {
        if (id != musaitlik.MusaitlikId) return NotFound();

        await KurallariKontrolEt(musaitlik);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(musaitlik.VeterinerId);
            return View(musaitlik);
        }

        _context.Update(musaitlik);
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = "Çalışma saati güncellendi.";
        return RedirectToAction(nameof(Index), new { veterinerId = musaitlik.VeterinerId });
    }

    // GET: /Admin/Musaitlik/Sil/5
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null) return NotFound();

        var musaitlik = await _context.Musaitlikler
            .Include(m => m.Veteriner)
            .FirstOrDefaultAsync(m => m.MusaitlikId == id);
        if (musaitlik == null) return NotFound();

        return View(musaitlik);
    }

    // POST: /Admin/Musaitlik/Sil/5
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilmeOnaylama(int id)
    {
        var musaitlik = await _context.Musaitlikler.FindAsync(id);
        if (musaitlik == null) return RedirectToAction(nameof(Index));

        int veterinerId = musaitlik.VeterinerId;
        _context.Musaitlikler.Remove(musaitlik);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Çalışma saati silindi.";
        return RedirectToAction(nameof(Index), new { veterinerId });
    }

    // ---------- Yardımcı metotlar ----------

    private async Task KurallariKontrolEt(Musaitlik m)
    {
        // 1. Bitiş başlangıçtan sonra olmalı
        if (m.BitisSaati <= m.BaslangicSaati)
        {
            ModelState.AddModelError(nameof(m.BitisSaati), "Bitiş saati başlangıç saatinden sonra olmalıdır.");
            return;
        }

        // 2. Kliniğin çalışma saatleri içinde olmalı
        var veteriner = await _context.Veterinerler
            .Include(v => v.Klinik)
            .FirstOrDefaultAsync(v => v.VeterinerId == m.VeterinerId);

        if (veteriner?.Klinik != null &&
            (m.BaslangicSaati < veteriner.Klinik.AcilisSaati || m.BitisSaati > veteriner.Klinik.KapanisSaati))
        {
            ModelState.AddModelError(string.Empty,
                $"Saatler kliniğin çalışma saatleri ({veteriner.Klinik.AcilisSaati:HH\\:mm} - {veteriner.Klinik.KapanisSaati:HH\\:mm}) içinde olmalıdır.");
        }

        // 3. Aynı veterinerin aynı gündeki diğer aralıklarıyla çakışmamalı
        bool cakismaVar = await _context.Musaitlikler.AnyAsync(x =>
            x.VeterinerId == m.VeterinerId &&
            x.Gun == m.Gun &&
            x.MusaitlikId != m.MusaitlikId &&
            x.BaslangicSaati < m.BitisSaati &&
            m.BaslangicSaati < x.BitisSaati);

        if (cakismaVar)
            ModelState.AddModelError(string.Empty, "Bu veterinerin o gün bu saatlerle çakışan başka bir çalışma aralığı var.");
    }

    private async Task ListeleriDoldur(int? seciliVeterinerId)
    {
        await VeterinerListesiDoldur(seciliVeterinerId);

        var tr = CultureInfo.GetCultureInfo("tr-TR");
        var gunler = new[]
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };
        ViewBag.Gunler = gunler.Select(g => new SelectListItem
        {
            Value = g.ToString(),
            Text = tr.DateTimeFormat.GetDayName(g)
        }).ToList();
    }

    private async Task VeterinerListesiDoldur(int? seciliVeterinerId)
    {
        var veterinerler = await _context.Veterinerler
            .Include(v => v.Klinik)
            .OrderBy(v => v.VeterinerAdi)
            .Select(v => new { v.VeterinerId, Ad = v.VeterinerAdi + " (" + v.Klinik!.KlinikAdi + ")" })
            .ToListAsync();

        ViewData["VeterinerId"] = new SelectList(veterinerler, "VeterinerId", "Ad", seciliVeterinerId);
    }
}