using System.Reflection;
using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using EmlakPortali.Helpers;
using EmlakPortali.Hubs;
using EmlakPortali.Localisation;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Program.cs uygulamanın başladığı yer.
// Üst kısımda servisleri kaydediyorum (builder.Services...), alt kısımda istek gelince
// hangi sırayla ne çalışacağını (middleware) belirliyorum.

var builder = WebApplication.CreateBuilder(args);

// MVC yapısı. AutoValidateAntiforgeryToken: tüm POST isteklerinde CSRF token kontrol edilsin.
builder.Services.AddControllersWithViews(opt => opt.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Repository sınıflarımı Dependency Injection'a kaydediyorum (AddScoped = her istek için bir nesne)
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<ListingRepository>();
builder.Services.AddScoped<ListingPhotoRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<CityRepository>();
builder.Services.AddScoped<FavoriteRepository>();
builder.Services.AddScoped<MessageRepository>();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon"));
});

builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 5;
    config.IsDismissable = true;
    config.Position = NotyfPosition.BottomRight;
});

// ASP.NET Identity üyelik sistemi: parola kuralları, tekil e-posta ve hesap kilitleme
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 3;                      // 3 yanlış denemede
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3); // 3 dakika kilitle
})
.AddDefaultTokenProviders()
.AddErrorDescriber<ErrorDescription>()
.AddEntityFrameworkStores<AppDbContext>()
.AddClaimsPrincipalFactory<AppClaimsFactory>();

builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.Cookie.Name = "EmlakPortaliAuth";
    opt.LoginPath = "/Home/Login";
    opt.LogoutPath = "/Home/Logout";
    opt.AccessDeniedPath = "/Home/AccessDenied";
    opt.ExpireTimeSpan = TimeSpan.FromDays(3);
    opt.SlidingExpiration = true;
});

// Her istekte güvenlik damgasını kontrol ediyorum: üyeyi pasif yapınca veya rolünü değiştirince oturumu hemen düşüyor
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero);

// SignalR: sayfa yenilenmeden canlı bildirim
builder.Services.AddSignalR();
builder.Services.AddScoped<Notifier>();

var app = builder.Build();

// Uygulama açılınca bekleyen migration'ları uyguluyorum ve hiç kullanıcı yoksa ilk yöneticiyi ekliyorum
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
    await SeedData.SeedAdminAsync(scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Türkçe ayar: fiyatlarda binlik ayıracı nokta olsun diye
app.UseRequestLocalization("tr-TR");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Sıra önemli: önce Authentication (kimsin?), sonra Authorization (yetkin var mı?)
app.UseAuthentication();
app.UseAuthorization();
app.UseNotyf();

// Varsayılan sayfa genel arayüzün ana sayfası
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHub<GeneralHub>("/general-hub");

app.Run();
