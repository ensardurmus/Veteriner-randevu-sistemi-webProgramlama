using g231210064_veteriner.Data;
using g231210064_veteriner.Mcp;
using g231210064_veteriner.Models;
using g231210064_veteriner.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

//servisleri burada kaydediyoruz
builder.Services.AddControllersWithViews();

//veritabanını tanıması için buraya ekliyoruz
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//iş kurallarının olduğu servislerimizi ekliyoruz, mvc, api ve mcp hepsi bunları kullanıyor
builder.Services.AddScoped<EvcilHayvanService>();
builder.Services.AddScoped<RandevuService>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => //kullanıcı tipimiz ApplicationUser, rol tipimiz IdentityRole
{//kayıt, giriş, parola özetleme gibi işleri identity üstleniyor
    //identity varsayılan olarak büyük harf, rakam ve sembol istiyor, yönergedeki admin şifresi sau 3 karakter bu kurala takılırdı
    //o yüzden kuralları gevşetiyoruz, gerçek sistemde buna gerek yok ödevde istendiği için yaptık
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;//aynı e-postayla birden fazla hesap açılmasını engelliyoruz
})
.AddEntityFrameworkStores<ApplicationDbContext>()//kullanıcıları ve rolleri kendi postgresql veritabanımızda saklıyoruz
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Giris";
    options.AccessDeniedPath = "/Account/ErisimReddi";

    //api ile başlayan isteklerde giriş sayfasına yönlendirmek yerine 401 dönüyoruz
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };

    //api ile başlayan isteklerde yetkisiz kullanıcıya 403 dönüyoruz
    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
        else
            context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

//mcp için cookie şemasının yanına anahtarla giriş yapılan ikinci bir şema ekliyoruz
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpAnahtarKimlikDogrulama>(McpAnahtarKimlikDogrulama.SemaAdi, null);

//mcp ucuna sadece geçerli anahtarı olan üyeler girebilsin diye politika tanımlıyoruz
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("McpKullanicisi", policy => policy
        .AddAuthenticationSchemes(McpAnahtarKimlikDogrulama.SemaAdi)
        .RequireAuthenticatedUser()
        .RequireRole("Uye"));
});

//mcp araçları o anki isteği yapan kullanıcıya buradan ulaşıyor
builder.Services.AddHttpContextAccessor();

//mcp sunucusunu http üzerinden açıyoruz, araçları [McpServerToolType] sınıflarından kendisi buluyor
builder.Services.AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithToolsFromAssembly();

//api uçlarını denemek için swagger ekliyoruz
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//swagger sadece geliştirme ortamında açık
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//türkçe kültürü sabitliyoruz, ondalıklı sayılarda virgülü de kabul etsin diye ekledik
var kultur = new System.Globalization.CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(kultur),
    SupportedCultures = new[] { kultur },
    SupportedUICultures = new[] { kultur }
});

//SeedData sınıfı çalışsın diye ekledik, rolleri ve admin kullanıcısını oluşturuyor
using (var scope = app.Services.CreateScope())
{//DbContext ve managerlar kapsamlı (scoped) servisler, uygulama başlarken bir istek olmadığı için geçici kapsam açıyoruz
    await SeedData.Initialize(scope.ServiceProvider);//await kullandığımız için program zaten async çalışıyor, ekstra bir şey gerekmiyor
}

//istek hattını burada kuruyoruz
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();//tarayıcıya siteye sadece https ile girmesini söylüyoruz
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();//önce kimlik doğrulama yapıyoruz yani kim olduğuna bakıyoruz
app.UseAuthorization();//sonra yetkilendirme yapıyoruz yani buna izni var mı ona bakıyoruz

app.MapStaticAssets();

//mcp ucunu /mcp adresine bağlıyoruz ve yukarıdaki politikayla koruyoruz
app.MapMcp("/mcp").RequireAuthorization("McpKullanicisi");

//admin area'sı için bu route'u ekledik
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
//area:exists sadece gerçekten var olan area adlarını eşleştiriyor, yoksa normal route'a düşüyor
//default'tan önce yazılmalı, genel olan önce olursa admin adresleri yanlış yorumlanır, sıra önemli

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();