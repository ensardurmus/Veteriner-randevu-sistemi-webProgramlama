using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.DTOs;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Controllers.Api
{
    [ApiController]
    [Route("api/uygun-saatler")]
    [AllowAnonymous]
    public class UygunSaatlerController : ControllerBase
    {
        private readonly RandevuService _randevuServisi;

        public UygunSaatlerController(RandevuService randevuServisi)
        {
            _randevuServisi = randevuServisi;
        }

        // GET /api/uygun-saatler?hizmetId=2&tarih=2026-12-21
        [HttpGet]
        public async Task<ActionResult<UygunSaatCevapDto>> Getir([FromQuery] int? hizmetId, [FromQuery] DateOnly? tarih)
        {
            if (hizmetId == null || tarih == null)
                return BadRequest(new { mesaj = "hizmetId ve tarih (yyyy-MM-dd) parametreleri zorunludur." });

            if (tarih < DateOnly.FromDateTime(DateTime.Today))
                return BadRequest(new { mesaj = "Geçmiş bir tarih için sorgu yapılamaz." });

            var hizmet = await _randevuServisi.HizmetGetirAsync(hizmetId.Value);
            if (hizmet == null)
                return NotFound(new { mesaj = "Hizmet bulunamadı." });

            var saatler = await _randevuServisi.UygunSaatleriGetirAsync(hizmetId.Value, tarih.Value);

            var veterinerler = saatler
                .GroupBy(s => new { s.VeterinerId, s.VeterinerAdi })
                .Select(g => new UygunVeterinerDto(
                    g.Key.VeterinerId,
                    g.Key.VeterinerAdi,
                    g.Select(s => s.Saat.ToString("HH:mm")).ToList()))
                .ToList();

            return Ok(new UygunSaatCevapDto(hizmet.HizmetId, hizmet.HizmetAdi, hizmet.SureDakika, tarih.Value, veterinerler));
        }
    }
}