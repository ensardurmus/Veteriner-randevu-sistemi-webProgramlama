using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using g231210064_veteriner.Models;

namespace g231210064_veteriner.Mcp
{
    // "Authorization: Bearer <anahtar>" başlığını okuyup kullanıcıyı tanıyan kimlik doğrulama şeması
    public class McpAnahtarKimlikDogrulama : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SemaAdi = "McpAnahtar";

        private readonly UserManager<ApplicationUser> _userManager;

        public McpAnahtarKimlikDogrulama(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            UserManager<ApplicationUser> userManager)
            : base(options, logger, encoder)
        {
            _userManager = userManager;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string? baslik = Request.Headers.Authorization;

            if (string.IsNullOrEmpty(baslik) || !baslik.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.NoResult();   // anahtar yok → giriş yapılmamış

            string anahtar = baslik["Bearer ".Length..].Trim();
            string ozet = McpAnahtarYardimcisi.Ozetle(anahtar);

            var kullanici = await _userManager.Users.FirstOrDefaultAsync(u => u.McpAnahtarHash == ozet);
            if (kullanici == null)
                return AuthenticateResult.Fail("Geçersiz MCP anahtarı.");

            var roller = await _userManager.GetRolesAsync(kullanici);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, kullanici.Id),
                new(ClaimTypes.Name, kullanici.UserName ?? "")
            };
            claims.AddRange(roller.Select(r => new Claim(ClaimTypes.Role, r)));

            var kimlik = new ClaimsIdentity(claims, SemaAdi);
            var bilet = new AuthenticationTicket(new ClaimsPrincipal(kimlik), SemaAdi);
            return AuthenticateResult.Success(bilet);
        }
    }
}