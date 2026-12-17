using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.DTOs;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Controllers.Api
{
    [ApiController]
    [Route("api/hayvanlar")]
    [Authorize(Roles = "Uye")]
    public class HayvanlarController : ControllerBase
    {
        private readonly EvcilHayvanService _hayvanServisi;
        private readonly UserManager<ApplicationUser> _userManager;

        public HayvanlarController(EvcilHayvanService hayvanServisi, UserManager<ApplicationUser> userManager)
        {
            _hayvanServisi = hayvanServisi;
            _userManager = userManager;
        }

        private string KullaniciId => _userManager.GetUserId(User)!;

        // GET /api/hayvanlar
        [HttpGet]
        public async Task<ActionResult<List<HayvanDto>>> Listele()
        {
            var hayvanlar = await _hayvanServisi.HayvanlariGetirAsync(KullaniciId);

            return Ok(hayvanlar.Select(h => new HayvanDto(
                h.HayvanId, h.HayvanAdi, h.HayvanTuru, h.HayvanIrki, h.DogumTarihi, h.Kilo)).ToList());
        }

        // GET /api/hayvanlar/5/asilar
        [HttpGet("{id:int}/asilar")]
        public async Task<ActionResult<AsiTakvimiDto>> AsiTakvimi(int id)
        {
            var takvim = await _hayvanServisi.AsiTakvimiGetirAsync(id, KullaniciId);

            if (takvim == null)
                return NotFound(new { mesaj = "Hayvan bulunamadı." });

            return Ok(takvim);
        }
    }
}