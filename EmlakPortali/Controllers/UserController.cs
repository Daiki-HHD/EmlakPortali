using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Helpers;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Kullanıcı yönetimi (sadece Admin). Kullanıcı ekleme, rol verme, pasif yapma, silme.
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly ListingRepository _listingRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;
        private readonly PasswordHasher<User> _hasher = new();

        public UserController(UserRepository userRepository, ListingRepository listingRepository, IMapper mapper, INotyfService notyf, IWebHostEnvironment env)
        {
            _userRepository = userRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
            _notyf = notyf;
            _env = env;
        }

        // UserModel'de parola alanı olmadığı için listede parola hash'leri sayfaya gitmiyor
        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            return View(_mapper.Map<List<UserModel>>(users));
        }

        public IActionResult Add()
        {
            return View();
        }

        // Kayıt formuyla aynı alanlar olduğu için burada da RegisterModel kullandım
        [HttpPost]
        public async Task<IActionResult> Add(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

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

            var user = new User
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                Phone = model.Phone,
                Role = "Uye",   // yeni kullanıcı üye olarak eklenir, gerekirse Düzenle'den Admin yapılır
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now,
                PhotoUrl = model.PhotoFile == null ? "no-img.png" : await FileHelper.SaveAsync(model.PhotoFile, _env.WebRootPath, "userPhotos")
            };
            user.Password = _hasher.HashPassword(user, model.Password);
            await _userRepository.AddAsync(user);

            _notyf.Success("Üye Kaydı Yapılmıştır.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();
            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Son aktif yöneticiyi üyeye düşürmeye veya pasif yapmaya izin vermiyorum,
            // yoksa sistemde paneli yönetecek kimse kalmaz
            if ((model.Role != "Admin" || !model.IsActive) && IsLastAdmin(user))
            {
                _notyf.Error("Sistemde En Az Bir Adet Aktif Yönetici Olması Gerekir!");
                return View(model);
            }
            if (_userRepository.Where(s => s.Email == model.Email && s.Id != model.Id).Any())
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Phone = model.Phone;
            user.Role = model.Role;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);
            _notyf.Success("Kullanıcı Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();
            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Silinemeyecek durumlar:
            // 1. Yönetici kendi hesabını silemez
            // 2. Son aktif yönetici silinemez
            // 3. İlanı olan üye silinemez (ilanlar sahipsiz kalmasın), onun yerine pasif yapılabilir
            string error = null;
            if (user.Id == int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)))
                error = "Kendi hesabınızı silemezsiniz!";
            else if (IsLastAdmin(user))
                error = "Sistemde En Az Bir Adet Aktif Yönetici Olması Gerekir!";
            else if (_listingRepository.Where(x => x.UserId == user.Id).Any())
                error = "Bu üyenin ilanları bulunduğu için silinemez! Pasif yapabilirsiniz.";

            if (error != null)
            {
                _notyf.Error(error);
                return RedirectToAction("Index");
            }

            await _userRepository.DeleteAsync(user.Id);
            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }

        // Bu kullanıcı sistemdeki tek aktif yönetici mi?
        private bool IsLastAdmin(User user)
        {
            return user.Role == "Admin" && user.IsActive
                && _userRepository.Where(s => s.Role == "Admin" && s.IsActive).Count() < 2;
        }
    }
}
