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
            //userManager kullanıcı oluşturma rol atama ve SignInManager giriş çıkış cookie servislerini istiyoruz burada 
            //Program.cs te ADdIdentity yazdık o veriyor bize sistem kendisi veriyor bunları _ ile başlayan değişkenlerde saklayıp tüm 
            //kısımda kullanıyoruz 
            _userManager = userManager;
            _signInManager = signInManager;
        }


        //sisteme kaydolmak isteyen kullanıcılar için aşağıdaki
        [HttpGet]//sayfa ilk açıldığında boş ekranı gösterir form gönderilince post çalışacak ondan get dedik 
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
                UserName = model.Email,//kullanıcı adını e posta yapıyoruz çünkü girişler  eposta üzerinden olacak 
                Email = model.Email,
                AdSoyad = model.AdSoyad,
                TelefonNo = model.Telefon
            };

            var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre);//parolayı özetleyip kaydeder

            if (sonuc.Succeeded) {
                //başarılıysa kayıt otomatik üye olursunuz siteden kimse kendini admin ya da veteriner yapamaz 
                await _userManager.AddToRoleAsync(kullanici, "Uye");
                await _signInManager.SignInAsync(kullanici, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }
            return View(model);//başarısızsa işlem e posta kayıtlıysa mesela Identitynin hata mesajlarını forma ekleyip formu geri gösteriyoruz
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

            var sonuc = await _signInManager.PasswordSignInAsync(//UserName i e posta yaptığımız için e postayı veriyoruz 
                model.Email, model.Sifre, model.BeniHatirla, lockoutOnFailure: false);
            //BeniHatirla true ise kullanıcı kapatsa da oturum kalır rahat girebilir tekrar 
            //lockoutOnFailure kısmı da yanlış girişlerde site kilitlemesin diye küçük önlem 
            
            if (sonuc.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);
                //returnUrl kısmı da giriş yapmamış biri atıyorum /Randevu/Olustur a girmeye çalışırsa sistem onu Giris e yollar giriş sonrası oraya geri
                //döner
                return RedirectToAction("Index", "Home");
            }
            //hata mesajında hangisinin yanlış olduğunu net şekilde söylemedik güvenlik açısından hangisinin yanlış olduğu bilinmesin direkt 
            ModelState.AddModelError(string.Empty, "E-Posta veya şifre hatalı kontrole edin");
            return View(model);

        }

        //çıkış işlemleri için bu kısım 
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]//sadece giriş yapmış kullanıcı çağırabilir
        public async Task<IActionResult> Cikis()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }


        //yetkisiz erişim sağlama durumu
        [HttpGet]
        public IActionResult ErisimReddi()
        {
            return View();
        }

    }
}
