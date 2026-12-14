using Microsoft.AspNetCore.Mvc;
using g231210064_veteriner.Models;
using g231210064_veteriner.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace g231210064_veteriner.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        //sisteme kaydolmak isteyen kullanıcılar için aşağıdaki
        [HttpGet]
        public IActionResult Kaydol()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kaydol(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kullanici = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                AdSoyad = model.AdSoyad,
                TelefonNo = model.Telefon
            };

            var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre);

            if (sonuc.Succeeded) {
                await _userManager.AddToRoleAsync(kullanici, "Uye");
                await _signInManager.SignInAsync(kullanici, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        //giriş işlemleri için bu kısım 
        [HttpGet]
        public IActionResult Giris(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if(!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _signInManager.PasswordSignInAsync(
                model.Email, model.Sifre, model.BeniHatirla, lockoutOnFailure: false);

            if (sonuc.Succeeded)
            {
                
            }
        }
    }
}
