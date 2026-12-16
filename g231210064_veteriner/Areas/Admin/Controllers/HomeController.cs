using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace g231210064_veteriner.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        [Area("Admin")]//404 hatası almamak için yazıldı  
        [Authorize(Roles = "Admin")]//sınıfnı tüm acitonları sadece admine açılır 

        public IActionResult Index()
        {
            return View();
        }
    }
}
