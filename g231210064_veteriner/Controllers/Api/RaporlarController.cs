using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.DTOs;
using g231210064_veteriner.Models;

namespace g231210064_veteriner.Controllers.Api
{
    [ApiController]
    [Route("api/raporlar")]
    [Authorize(Roles = "Admin")]
    public class RaporlarController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RaporlarController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/raporlar/hizmet-ciro?baslangic=2026-12-01&bitis=2026-12-31
        [HttpGet("hizmet-ciro")]
        public async Task<ActionResult<List<HizmetRaporDto>>> HizmetCiro(
            [FromQuery] DateOnly? baslangic, [FromQuery] DateOnly? bitis)
        {
            if (baslangic != null && bitis != null && baslangic > bitis)
                return BadRequest(new { mesaj = "Başlangıç tarihi bitiş tarihinden sonra olamaz." });

            // Reddedilen randevular rapora girmez
            var sorgu = _context.Randevular.Where(r => r.Durum != RandevuDurumu.Reddedildi);

            if (baslangic != null) sorgu = sorgu.Where(r => r.Tarih >= baslangic);
            if (bitis != null) sorgu = sorgu.Where(r => r.Tarih <= bitis);

            var rapor = await sorgu
                .GroupBy(r => new { r.HizmetId, r.Hizmet!.HizmetAdi, KlinikAdi = r.Hizmet.Klinik!.KlinikAdi })
                .Select(g => new HizmetRaporDto(
                    g.Key.HizmetId,
                    g.Key.HizmetAdi,
                    g.Key.KlinikAdi,
                    g.Count(),
                    g.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                    g.Sum(r => r.Durum == RandevuDurumu.Tamamlandi ? r.Ucret : 0m)))
                .ToListAsync();

            return Ok(rapor.OrderByDescending(x => x.Ciro).ThenByDescending(x => x.RandevuSayisi).ToList());
        }
    }
}