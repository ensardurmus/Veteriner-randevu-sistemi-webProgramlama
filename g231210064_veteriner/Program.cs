using g231210064_veteriner.Data;
using g231210064_veteriner.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//veritabanını tanıması için buraya ekliyoruz 
builder.Services.AddDbContext<ApplicationDbContext>(options => 
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => //kullanıcı tipim ApplicationUser rol tipi IdentityRole 
{//kayıt, giriş, parola özetleme gibi işleri Identity üstlenir 
    //Identity varsayılan olarak büyük harf, rakam ve sembol ister. Yönergedeki admin şifresi sau 3 karakter bu kurala takılırdı normalde
    //o yüzden kuralları gevşetiyoruz burada gerçek sistemde bu kısma gerek yok ödevde istenen sau diye yaptık
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;//aynı e postayla birden fazla hesap açılmasını engeller 
})
.AddEntityFrameworkStores<ApplicationDbContext>()//kullanıcıları ve rolleri kendi postgresql veritabanında saklanmasını söylüyoruz
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

//SeedData classı çalışsın diye ekledik
using (var scope = app.Services.CreateScope())
{//DbContext ve Managerlar kapsamlı(scoped) servisler uygulama başlarken bir istek olmadığı için geçici kapsam açarız 
    await SeedData.Initialize(scope.ServiceProvider);//await kullandığımız için Program zaten async çalışır ekstra bir şey gerekmez 
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();//önce kimlik doğrulama yapacağız ardından giriş işlemi sonra yetkilendirme yani authorization

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
