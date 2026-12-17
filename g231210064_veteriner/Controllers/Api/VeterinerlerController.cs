using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using g231210064_veteriner.Data;
using g231210064_veteriner.DTOs;

namespace g231210064_veteriner.Controllers.Api
{
    [ApiController]
    [Route("api/veterinerler")]
    [AllowAnonymous]
    public class VeterinerlerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VeterinerlerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/veterinerler?klinikId=1&uzmanlik=cerrahi
        [HttpGet]
        public async Task<ActionResult<List<VeterinerDto>>> Listele([FromQuery] int? klinikId, [FromQuery] string? uzmanlik)
        {
            var sorgu = _context.Veterinerler.AsQueryable();

            if (klinikId != null)
                sorgu = sorgu.Where(v => v.KlinikId == klinikId);

            if (!string.IsNullOrWhiteSpace(uzmanlik))
                sorgu = sorgu.Where(v => v.UzmanlikAlani.ToLower().Contains(uzmanlik.ToLower()));

            var sonuc = await sorgu
                .OrderBy(v => v.VeterinerAdi)
                .Select(v => new VeterinerDto(
                    v.VeterinerId,
                    v.VeterinerAdi,
                    v.UzmanlikAlani,
                    v.Klinik!.KlinikAdi,
                    v.VeterinerHizmetleri.Select(vh => vh.Hizmet!.HizmetAdi).ToList()))
                .ToListAsync();

            return Ok(sonuc);
        }

        // GET /api/veterinerler/3
        [HttpGet("{id:int}")]
        public async Task<ActionResult<VeterinerDto>> Getir(int id)
        {
            var veteriner = await _context.Veterinerler
                .Where(v => v.VeterinerId == id)
                .Select(v => new VeterinerDto(
                    v.VeterinerId, v.VeterinerAdi, v.UzmanlikAlani, v.Klinik!.KlinikAdi,
                    v.VeterinerHizmetleri.Select(vh => vh.Hizmet!.HizmetAdi).ToList()))
                .FirstOrDefaultAsync();

            if (veteriner == null)
                return NotFound(new { mesaj = "Veteriner bulunamadı." });

            return Ok(veteriner);
        }
    }
}