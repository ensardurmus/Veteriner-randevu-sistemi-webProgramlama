using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.Models;
using g231210064_veteriner.ViewModels;

namespace g231210064_veteriner.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VeterinerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /Admin/Veteriner
    public async Task<IActionResult> Index()
    {
        var veterinerler = await _context.Veterinerler
            .Include(v => v.Klinik)
            .Include(v => v.User)
            .Include(v => v.VeterinerHizmetleri).ThenInclude(vh => vh.Hizmet)
            .OrderBy(v => v.VeterinerAdi)
            .ToListAsync();

        return View(veterinerler);
    }

    // GET: /Admin/Veteriner/Detay/5
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null) return NotFound();

        var veteriner = await _context.Veterinerler
            .Include(v => v.Klinik)
            .Include(v => v.User)
            .Include(v => v.VeterinerHizmetleri).ThenInclude(vh => vh.Hizmet)
            .FirstOrDefaultAsync(v => v.VeterinerId == id);
        if (veteriner == null) return NotFound();

        return View(veteriner);
    }

    // GET: /Admin/Veteriner/YeniVeteriner
    public async Task<IActionResult> YeniVeteriner()
    {
        await ListeleriDoldur();
        return View(new VeterinerFormViewModel());
    }

    // POST: /Admin/Veteriner/YeniVeteriner
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> YeniVeteriner(VeterinerFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Yeni veteriner için şifre zorunludur.");

        if (await _userManager.FindByEmailAsync(model.Email) != null)
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta ile kayıtlı bir kullanıcı zaten var.");

        await HizmetlerKlinigeAitMi(model);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(model.KlinikId);
            return View(model);
        }

        // Hesap ve veteriner kaydı birlikte oluşsun: biri başarısız olursa ikisi de geri alınır
        await using var islem = await _context.Database.BeginTransactionAsync();

        var kullanici = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true,
            AdSoyad = model.VeterinerAdi,
            TelefonNo = model.Telefon
        };

        var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre!);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);

            await ListeleriDoldur(model.KlinikId);
            return View(model);
        }

        await _userManager.AddToRoleAsync(kullanici, "Veteriner");

        var veteriner = new Veteriner
        {
            VeterinerAdi = model.VeterinerAdi,
            UzmanlikAlani = model.UzmanlikAlani,
            KlinikId = model.KlinikId,
            UserId = kullanici.Id
        };

        foreach (var hizmetId in model.SeciliHizmetIdleri)
            veteriner.VeterinerHizmetleri.Add(new VeterinerHizmet { HizmetId = hizmetId });

        _context.Veterinerler.Add(veteriner);
        await _context.SaveChangesAsync();
        await islem.CommitAsync();

        TempData["Mesaj"] = "Veteriner ve giriş hesabı oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Veteriner/Duzenle/5
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null) return NotFound();

        var veteriner = await _context.Veterinerler
            .Include(v => v.User)
            .Include(v => v.VeterinerHizmetleri)
            .FirstOrDefaultAsync(v => v.VeterinerId == id);
        if (veteriner == null) return NotFound();

        var model = new VeterinerFormViewModel
        {
            VeterinerId = veteriner.VeterinerId,
            VeterinerAdi = veteriner.VeterinerAdi,
            UzmanlikAlani = veteriner.UzmanlikAlani,
            KlinikId = veteriner.KlinikId,
            Email = veteriner.User?.Email ?? "",
            Telefon = veteriner.User?.TelefonNo ?? "",
            SeciliHizmetIdleri = veteriner.VeterinerHizmetleri.Select(vh => vh.HizmetId).ToList()
        };

        await ListeleriDoldur(model.KlinikId);
        return View(model);
    }

    // POST: /Admin/Veteriner/Duzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, VeterinerFormViewModel model)
    {
        if (id != model.VeterinerId) return NotFound();

        // Hesap bilgileri bu ekranda değişmiyor, doğrulamadan çıkar
        ModelState.Remove(nameof(model.Email));
        ModelState.Remove(nameof(model.Telefon));

        await HizmetlerKlinigeAitMi(model);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(model.KlinikId);
            return View(model);
        }

        var veteriner = await _context.Veterinerler
            .Include(v => v.VeterinerHizmetleri)
            .FirstOrDefaultAsync(v => v.VeterinerId == id);
        if (veteriner == null) return NotFound();

        veteriner.VeterinerAdi = model.VeterinerAdi;
        veteriner.UzmanlikAlani = model.UzmanlikAlani;
        veteriner.KlinikId = model.KlinikId;

        // Eski hizmet bağlantılarını sil, işaretlenenleri yeniden ekle
        veteriner.VeterinerHizmetleri.Clear();
        foreach (var hizmetId in model.SeciliHizmetIdleri)
            veteriner.VeterinerHizmetleri.Add(new VeterinerHizmet { HizmetId = hizmetId });

        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Veteriner güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Veteriner/Sil/5
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null) return NotFound();

        var veteriner = await _context.Veterinerler
            .Include(v => v.Klinik)
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.VeterinerId == id);
        if (veteriner == null) return NotFound();

        return View(veteriner);
    }

    // POST: /Admin/Veteriner/Sil/5
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilmeOnaylama(int id)
    {
        var veteriner = await _context.Veterinerler.FindAsync(id);
        if (veteriner == null) return RedirectToAction(nameof(Index));

        var userId = veteriner.UserId;

        try
        {
            _context.Veterinerler.Remove(veteriner);
            await _context.SaveChangesAsync();

            // Veteriner silindiyse giriş hesabını da sil
            if (userId != null)
            {
                var kullanici = await _userManager.FindByIdAsync(userId);
                if (kullanici != null) await _userManager.DeleteAsync(kullanici);
            }

            TempData["Mesaj"] = "Veteriner silindi.";
        }
        catch (DbUpdateException)
        {
            TempData["Hata"] = "Bu veterinerin randevuları olduğu için silinemez.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Açılır liste (klinikler) ve checkbox listesi (hizmetler) için veri hazırlar
    private async Task ListeleriDoldur(int? seciliKlinikId = null)
    {
        ViewData["KlinikId"] = new SelectList(
            await _context.Klinikler.OrderBy(k => k.KlinikAdi).ToListAsync(),
            "KlinikId", "KlinikAdi", seciliKlinikId);

        ViewBag.Hizmetler = await _context.Hizmetler
            .Include(h => h.Klinik)
            .OrderBy(h => h.Klinik!.KlinikAdi)
            .ThenBy(h => h.HizmetAdi)
            .ToListAsync();
    }

    // İşaretlenen hizmetler seçilen kliniğe mi ait?
    private async Task HizmetlerKlinigeAitMi(VeterinerFormViewModel model)
    {
        if (!model.SeciliHizmetIdleri.Any()) return;

        bool baskaKlinikHizmetiVar = await _context.Hizmetler
            .AnyAsync(h => model.SeciliHizmetIdleri.Contains(h.HizmetId) && h.KlinikId != model.KlinikId);

        if (baskaKlinikHizmetiVar)
            ModelState.AddModelError(nameof(model.SeciliHizmetIdleri),
                "Yalnızca seçilen kliniğe ait hizmetler işaretlenebilir.");
    }
}