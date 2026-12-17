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
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Kullanıcı yönetimi (sadece Admin). Kullanıcı ekleme, rol verme, pasif yapma, silme.
    [Authorize(Roles = AppRole.Admin)]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly ListingRepository _listingRepository;
        private readonly MessageRepository _messageRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, ListingRepository listingRepository,
            MessageRepository messageRepository, IMapper mapper, INotyfService notyf, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _listingRepository = listingRepository;
            _messageRepository = messageRepository;
            _mapper = mapper;
            _notyf = notyf;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(x => x.FullName).ToListAsync();
            var models = new List<UserModel>();
            foreach (var user in users)
            {
                var model = _mapper.Map<UserModel>(user);
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                models.Add(model);
            }
            return View(models);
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

            var user = new AppUser
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.Phone,
                PhotoUrl = "no-img.png",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
                return View(model);
            }
            await _userManager.AddToRoleAsync(user, AppRole.Uye);   // rolleri Düzenle sayfasından değiştirilebilir
            if (model.PhotoFile != null)
            {
                user.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _env.WebRootPath, "userPhotos");
                await _userManager.UpdateAsync(user);
            }
            _notyf.Success("Üye Kaydı Yapılmıştır.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var model = _mapper.Map<UserModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            await LoadRolesAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();
            model.PhotoUrl = user.PhotoUrl;
            model.UserName = user.UserName;
            await LoadRolesAsync();
            if (!ModelState.IsValid) return View(model);

            // Son aktif yöneticinin yetkisini almaya veya pasif yapmaya izin vermiyorum
            if ((!model.Roles.Contains(AppRole.Admin) || !model.IsActive) && await IsLastAdminAsync(user))
            {
                _notyf.Error("Sistemde En Az Bir Adet Aktif Yönetici Olması Gerekir!");
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
                return View(model);
            }

            // Rol ataması: işareti kaldırılanları siliyorum, yeni işaretlenenleri ekliyorum
            var current = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, current.Except(model.Roles));
            await _userManager.AddToRolesAsync(user, model.Roles.Except(current));
            // Güvenlik damgasını değiştirince kullanıcının açık oturumu düşüyor, yeni yetkiler hemen geçerli oluyor
            if (user.Id != User.FindFirstValue(ClaimTypes.NameIdentifier)) await _userManager.UpdateSecurityStampAsync(user);

            _notyf.Success("Kullanıcı Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Silinemeyecek durumlar: kendi hesabı, son aktif yönetici, ilanı olan üye
            string error = null;
            if (user.Id == User.FindFirstValue(ClaimTypes.NameIdentifier))
                error = "Kendi hesabınızı silemezsiniz!";
            else if (await IsLastAdminAsync(user))
                error = "Sistemde En Az Bir Adet Aktif Yönetici Olması Gerekir!";
            else if (await _listingRepository.Where(x => x.UserId == user.Id).AnyAsync())
                error = "Bu üyenin ilanları bulunduğu için silinemez! Pasif yapabilirsiniz.";

            if (error != null)
            {
                _notyf.Error(error);
                return RedirectToAction("Index");
            }

            await _messageRepository.Where(x => x.SenderId == user.Id || x.ReceiverId == user.Id).ExecuteDeleteAsync();
            await _userManager.DeleteAsync(user);
            FileHelper.Delete(_env.WebRootPath, "userPhotos", user.PhotoUrl);
            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }

        private async Task LoadRolesAsync()
        {
            ViewBag.Roles = await _roleManager.Roles.Select(x => x.Name).OrderBy(x => x).ToListAsync();
        }

        // Bu kullanıcı sistemdeki tek aktif yönetici mi?
        private async Task<bool> IsLastAdminAsync(AppUser user)
        {
            if (!user.IsActive || !await _userManager.IsInRoleAsync(user, AppRole.Admin)) return false;
            return (await _userManager.GetUsersInRoleAsync(AppRole.Admin)).Count(x => x.IsActive) < 2;
        }
    }
}
