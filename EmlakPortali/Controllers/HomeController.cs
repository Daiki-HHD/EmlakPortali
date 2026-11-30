using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using EmlakPortali.Helpers;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Giriş, üye olma ve çıkış işlemleri burada.
    // Bu controller'da [Authorize] yok çünkü giriş yapmamış kişinin de bu sayfaları açabilmesi lazım.
    public class HomeController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;          // wwwroot klasörünün yolunu almak için (fotoğraf kaydederken)
        private readonly PasswordHasher<User> _hasher = new();   // parolayı hash'lemek ve kontrol etmek için

        // Dependency Injection: bu nesneleri Program.cs'te kaydettiğim için ASP.NET otomatik veriyor
        public HomeController(UserRepository userRepository, INotyfService notyf, IWebHostEnvironment env)
        {
            _userRepository = userRepository;
            _notyf = notyf;
            _env = env;
        }

        // GET: giriş sayfasını açar
        public IActionResult Login()
        {
            return View();
        }

        // POST: giriş formu gönderilince çalışır
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            // Formdaki zorunlu alanlar boşsa sayfayı hata mesajlarıyla geri gösteriyorum
            if (!ModelState.IsValid) return View(model);

            // Kullanıcı adını buluyorum, sonra yazılan parolayı veritabanındaki hash ile karşılaştırıyorum.
            // Parolanın kendisi veritabanında olmadığı için düz karşılaştırma yapılamaz, VerifyHashedPassword kullanılıyor.
            var user = _userRepository.Where(s => s.UserName == model.UserName).SingleOrDefault();
            if (user == null || _hasher.VerifyHashedPassword(user, user.Password, model.Password) == PasswordVerificationResult.Failed)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }
            if (!user.IsActive)
            {
                _notyf.Error("Hesabınız pasif durumdadır. Yönetici ile iletişime geçiniz.");
                return View(model);
            }

            // Claim: kullanıcı hakkında cookie'de tuttuğum bilgiler.
            // Role claim'i sayesinde [Authorize(Roles = "Admin")] ve User.IsInRole("Admin") çalışıyor.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserName", user.UserName),
                new Claim("PhotoUrl", user.PhotoUrl),
                new Claim("Email", user.Email),
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = model.KeepMe   // "Beni Hatırla" seçildiyse cookie kalıcı olur
            };
            // Oturumu açan satır: claim'leri şifreli cookie olarak tarayıcıya yazar
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);

            return RedirectToAction("Index", "Admin");
        }

        // GET: üye olma sayfasını açar
        public IActionResult Register()
        {
            return View();
        }

        // POST: üye olma formu gönderilince çalışır
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Aynı kullanıcı adı veya e-posta ile ikinci kayıt olmasın
            if (_userRepository.Where(s => s.UserName == model.UserName).Any())
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }
            if (_userRepository.Where(s => s.Email == model.Email).Any())
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            // Siteden üye olan herkes "Uye" rolüyle kaydoluyor, Admin rolünü sadece yönetici verebilir
            var user = new User
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                Phone = model.Phone,
                Role = "Uye",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now,
                // Fotoğraf seçilmediyse varsayılan resim, seçildiyse wwwroot/userPhotos içine kaydediyorum
                PhotoUrl = model.PhotoFile == null ? "no-img.png" : await FileHelper.SaveAsync(model.PhotoFile, _env.WebRootPath, "userPhotos")
            };
            // Parolayı düz yazmak yerine hash'leyip kaydediyorum (MD5 yerine daha güvenli olan PasswordHasher)
            user.Password = _hasher.HashPassword(user, model.Password);
            await _userRepository.AddAsync(user);

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız");
            return RedirectToAction("Login");
        }

        // Çıkış. POST yaptım ki biri bir linke tıklatarak kullanıcının oturumunu kapatamasın.
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();   // cookie'yi siler
            return RedirectToAction("Login");
        }

        // Yetkisi olmayan sayfaya girmeye çalışan buraya yönlendiriliyor (Program.cs -> AccessDeniedPath)
        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
