using g231210064_veteriner.Data;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//veritabanını tanıması için buraya ekliyoruz 
builder.Services.AddDbContext<ApplicationDbContext>(options => 
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<EvcilHayvanService>();

builder.Services.AddScoped<RandevuService>();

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
    options.LoginPath = "/Account/Giris";
    options.AccessDeniedPath = "/Account/ErisimReddi";

    // /api ile başlayan isteklerde yönlendirme yerine HTTP durum kodu dön
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//virgülü de kabul etsin diye ekledik program.cs te 
var kultur = new System.Globalization.CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(kultur),
    SupportedCultures = new[] { kultur },
    SupportedUICultures = new[] { kultur }
});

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

//Admin mvcareası ekledik onun için bu kısım 
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
// area:exists kısmı sadece gerçekten var olan areaların adlarını eşleştirri yoksa normal route a düşer defaulttan önce yazılmalı bu admin için önce genel 
//olursa olmaz sıra önemli 

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
