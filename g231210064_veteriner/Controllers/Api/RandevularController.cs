using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.DTOs;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;

namespace g231210064_veteriner.Controllers.Api
{
    [ApiController]
    [Route("api/randevular")]
    [Authorize(Roles = "Uye")]
    public class RandevularController : ControllerBase
    {
        private readonly RandevuService _randevuServisi;
        private readonly UserManager<ApplicationUser> _userManager;

        public RandevularController(RandevuService randevuServisi, UserManager<ApplicationUser> userManager)
        {
            _randevuServisi = randevuServisi;
            _userManager = userManager;
        }

        private string KullaniciId => _userManager.GetUserId(User)!;

        private static RandevuDto DtoyaCevir(Randevu r) => new(
            r.RandevuId,
            r.EvcilHayvan?.HayvanAdi ?? "",
            r.Hizmet?.HizmetAdi ?? "",
            r.Veteriner?.VeterinerAdi ?? "",
            r.Tarih,
            r.BaslangicSaati.ToString("HH:mm"),
            r.SureDakika,
            r.Ucret,
            r.Durum.Yazi());

        // GET /api/randevular?durum=Bekliyor
        [HttpGet]
        public async Task<ActionResult<List<RandevuDto>>> Listele([FromQuery] RandevuDurumu? durum)
        {
            var randevular = await _randevuServisi.KullaniciRandevulariAsync(KullaniciId);

            if (durum != null)
                randevular = randevular.Where(r => r.Durum == durum).ToList();

            return Ok(randevular.Select(DtoyaCevir).ToList());
        }

        // GET /api/randevular/7
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RandevuDto>> Getir(int id)
        {
            var randevu = await _randevuServisi.KullaniciRandevusuGetirAsync(id, KullaniciId);

            if (randevu == null)
                return NotFound(new { mesaj = "Randevu bulunamadı." });

            return Ok(DtoyaCevir(randevu));
        }

        // POST /api/randevular
        [HttpPost]
        public async Task<ActionResult<RandevuDto>> Olustur([FromBody] RandevuOlusturDto istek)
        {
            // [ApiController] geçersiz modelde (eksik alan vb.) otomatik 400 döner

            var sonuc = await _randevuServisi.RandevuOlusturAsync(
                KullaniciId, istek.HayvanId, istek.HizmetId, istek.VeterinerId,
                istek.Tarih!.Value, istek.Saat!.Value);

            if (!sonuc.Basarili)
                return BadRequest(new { mesaj = sonuc.Mesaj });

            var randevu = await _randevuServisi.KullaniciRandevusuGetirAsync(sonuc.Id!.Value, KullaniciId);

            // 201 Created + Location başlığı: /api/randevular/{id}
            return CreatedAtAction(nameof(Getir), new { id = sonuc.Id }, DtoyaCevir(randevu!));
        }
    }
}