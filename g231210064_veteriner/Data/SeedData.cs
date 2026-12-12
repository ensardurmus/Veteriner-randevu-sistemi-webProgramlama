using g231210064_veteriner.Models;
using Microsoft.AspNetCore.Identity;


namespace g231210064_veteriner.Data
{
    public static class SeedData //classı bilerek static yaptık sınıftan türeti yapmadan kullanabilmek için direkt 
    {
        //amaç her açılldığında roller ve admin yoksa oluşturmak 
        public static async Task Initialize(IServiceProvider services)
        {//IServiceProvider services uygulamanın servis kutusu 
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();//GetRequiredServices ile Identitynin ilk yardımcısını aldık
            //rolemanager rolleri yönetir usermanager kullanıcıları yönetir 
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            //Roller
            string[] roller = { "Admin", "Veteriner", "Uye" };
            foreach (var rol in roller) //roller döngüsü gerekli var mı diye sorup bakar ona göre oluşturur kontrol olmasaydı her açışta zaten rol var uyarısı alırdık
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            //admin kullanıcısı
            string adminEmail = "g231210064@sakarya.edu.tr";
            var admin = await userManager.FindByEmailAsync(adminEmail);//admin daha önce oluştuysa null dönmez tekrar eklemeyiz 
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,  
                    Email = adminEmail,//giriş için eposta kullanacağımız için ikisinieşitledik
                    EmailConfirmed = true,//onay e postası göndermiyoruz o yüzden doğrulanmış gibi kabul ediyoruz 
                    AdSoyad = "Sistem Yöneticisi",
                    TelefonNo = "05000000000"

                };

                var sonuc = await userManager.CreateAsync(admin, "sau");//parolayı özetler (hash) saklar parolayı program.cs de gevşetilmiş 
                //şekilde geçmek zorunda 
                if(sonuc.Succeeded)//kayıt başarılı ise role atarız 
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}
