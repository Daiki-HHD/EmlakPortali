using System.Reflection;
using System.Security.Claims;
using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Program.cs uygulamanın başladığı yer.
// Üst kısımda servisleri kaydediyorum (builder.Services...), alt kısımda istek gelince
// hangi sırayla ne çalışacağını (middleware) belirliyorum.

var builder = WebApplication.CreateBuilder(args);

// MVC yapısını ekliyorum (Controller + View).
// AutoValidateAntiforgeryToken: tüm POST isteklerinde CSRF token kontrol edilsin diye ekledim.
// Böylece başka bir siteden sahte form gönderilemez.
builder.Services.AddControllersWithViews(opt => opt.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Repository sınıflarımı Dependency Injection'a kaydediyorum.
// Controller'ın constructor'ında istediğimde ASP.NET bunları otomatik veriyor.
// AddScoped = her istek (request) için bir tane nesne oluşturulur.
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<ListingRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<CityRepository>();
builder.Services.AddScoped<UserRepository>();

// Veritabanı bağlantısı: bağlantı cümlesini appsettings.json içindeki "sqlCon" dan okuyorum
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon"));
});

// AutoMapper: Mapping/MapProfile.cs içindeki eşleştirmeleri bulup kullanır
builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

// Notyf: işlem sonunda sağ altta çıkan bildirimler (Kategori Eklendi vb.)
builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 5;
    config.IsDismissable = true;
    config.Position = NotyfPosition.BottomRight;
});

// Cookie bazlı oturum açma.
// Kullanıcı giriş yapınca bilgileri şifreli bir cookie'ye yazılıyor, sonraki isteklerde bu cookie'ye bakılıyor.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.Cookie.Name = "EmlakPortaliAuth";
        opt.ExpireTimeSpan = TimeSpan.FromDays(3);       // oturum 3 gün geçerli
        opt.LoginPath = "/Home/Login";                    // giriş yapmayan buraya yönlendirilir
        opt.LogoutPath = "/Home/Logout";
        opt.AccessDeniedPath = "/Home/AccessDenied";      // yetkisi olmayan (örn. üye, admin sayfasına girerse) buraya gider
        opt.SlidingExpiration = false;
        // Her istekte kullanıcıyı veritabanından tekrar kontrol ediyorum.
        // Kullanıcı silindiyse, pasif yapıldıysa veya rolü değiştiyse oturumu hemen kapatılıyor.
        // Bunu yapmasaydım pasif yapılan üye cookie süresi bitene kadar (3 gün) girmeye devam edebilirdi.
        opt.Events.OnValidatePrincipal = async context =>
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var user = await db.Users.FindAsync(int.Parse(context.Principal.FindFirstValue(ClaimTypes.NameIdentifier)));
            if (user == null || !user.IsActive || !context.Principal.IsInRole(user.Role))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

// Uygulama açılınca bekleyen migration'ları uyguluyorum (veritabanı yoksa oluşturur)
// ve hiç kullanıcı yoksa ilk yönetici hesabını ekliyorum.
// Böylece başka bilgisayarda Update-Database yazmadan da çalışıyor.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    SeedData.SeedAdmin(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Türkçe ayar: fiyatlarda binlik ayıracı nokta olsun diye
app.UseRequestLocalization("tr-TR");
app.UseHttpsRedirection();
app.UseStaticFiles();      // wwwroot içindeki css, js, resim dosyaları

app.UseRouting();

// Sıra önemli: önce Authentication (kimsin?), sonra Authorization (yetkin var mı?)
app.UseAuthentication();
app.UseAuthorization();
app.UseNotyf();

// Varsayılan sayfa Admin/Index. Giriş yapılmamışsa [Authorize] yüzünden Login'e gider.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Index}/{id?}");

app.Run();
