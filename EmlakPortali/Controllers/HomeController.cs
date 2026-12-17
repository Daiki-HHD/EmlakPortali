using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using EmlakPortali.Helpers;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly CityRepository _cityRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly Notifier _notifier;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;

        public HomeController(ListingRepository listingRepository, CategoryRepository categoryRepository, CityRepository cityRepository,
            FavoriteRepository favoriteRepository, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
            Notifier notifier, INotyfService notyf, IWebHostEnvironment env)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _cityRepository = cityRepository;
            _favoriteRepository = favoriteRepository;
            _userManager = userManager;
            _signInManager = signInManager;
            _notifier = notifier;
            _notyf = notyf;
            _env = env;
        }

        private IQueryable<Listing> Published => _listingRepository.Where(x => x.IsActive)
            .Include(x => x.Category).Include(x => x.City).Include(x => x.Photos);

        public async Task<IActionResult> Index()
        {
            await LoadFilterListsAsync();
            ViewBag.CategoryCounts = await _listingRepository.Where(x => x.IsActive)
                .GroupBy(x => x.CategoryId).ToDictionaryAsync(g => g.Key, g => g.Count());
            return View(await Published.OrderByDescending(x => x.Created).Take(8).ToListAsync());
        }

        public async Task<IActionResult> Search(SearchModel model)
        {
            var query = Published;
            if (!string.IsNullOrWhiteSpace(model.Q))
                query = query.Where(x => x.Title.Contains(model.Q) || x.Description.Contains(model.Q) || x.District.Contains(model.Q));
            if (!string.IsNullOrEmpty(model.ListingType)) query = query.Where(x => x.ListingType == model.ListingType);
            if (model.CategoryId != null) query = query.Where(x => x.CategoryId == model.CategoryId);
            if (model.CityId != null) query = query.Where(x => x.CityId == model.CityId);
            if (model.MinPrice != null) query = query.Where(x => x.Price >= model.MinPrice);
            if (model.MaxPrice != null) query = query.Where(x => x.Price <= model.MaxPrice);
            if (model.MinSquareMeter != null) query = query.Where(x => x.SquareMeter >= model.MinSquareMeter);
            if (model.MaxSquareMeter != null) query = query.Where(x => x.SquareMeter <= model.MaxSquareMeter);
            if (!string.IsNullOrEmpty(model.RoomCount)) query = query.Where(x => x.RoomCount == model.RoomCount);
            if (model.IsFurnished) query = query.Where(x => x.IsFurnished);
            if (model.InSite) query = query.Where(x => x.InSite);
            if (model.IsCreditEligible) query = query.Where(x => x.IsCreditEligible);

            query = model.Sort switch
            {
                "price_asc" => query.OrderBy(x => x.Price),
                "price_desc" => query.OrderByDescending(x => x.Price),
                "m2_asc" => query.OrderBy(x => x.SquareMeter),
                "m2_desc" => query.OrderByDescending(x => x.SquareMeter),
                _ => query.OrderByDescending(x => x.Created)
            };

            model.TotalCount = await query.CountAsync();
            model.Page = Math.Clamp(model.Page, 1, Math.Max(1, model.PageCount));
            model.Results = await query.Skip((model.Page - 1) * SearchModel.PageSize).Take(SearchModel.PageSize).ToListAsync();
            await LoadFilterListsAsync();
            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var listing = await _listingRepository.Where(x => x.Id == id)
                .Include(x => x.Category).Include(x => x.City).Include(x => x.User).Include(x => x.Photos)
                .FirstOrDefaultAsync();
            if (listing == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isOwner = userId == listing.UserId;
            if (!listing.IsActive && !isOwner && !User.IsInRole(AppRole.Admin) && !User.IsInRole(AppRole.Moderator))
                return NotFound();

            if (listing.IsActive && !isOwner)
                await _listingRepository.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.ViewCount, x => x.ViewCount + 1));

            ViewBag.IsOwner = isOwner;
            ViewBag.IsFavorite = userId != null && await _favoriteRepository.Where(x => x.UserId == userId && x.ListingId == id).AnyAsync();
            ViewBag.Similar = await Published
                .Where(x => x.Id != id && x.CategoryId == listing.CategoryId && x.ListingType == listing.ListingType)
                .OrderByDescending(x => x.CityId == listing.CityId).ThenByDescending(x => x.Created)
                .Take(4).ToListAsync();
            return View(listing);
        }

        public IActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }
            if (!user.IsActive)
            {
                _notyf.Error("Hesabınız pasif durumdadır. Yönetici ile iletişime geçiniz.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, true);
            if (result.IsLockedOut)
            {
                _notyf.Error("Çok fazla hatalı deneme yapıldı. Hesabınız 3 dakika kilitlendi.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            var isStaff = await _userManager.IsInRoleAsync(user, AppRole.Admin) || await _userManager.IsInRoleAsync(user, AppRole.Moderator);
            return isStaff ? RedirectToAction("Index", "Admin") : RedirectToAction("Index");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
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
            await _userManager.AddToRoleAsync(user, AppRole.Uye);
            if (model.PhotoFile != null)
            {
                user.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _env.WebRootPath, "userPhotos");
                await _userManager.UpdateAsync(user);
            }
            await _notifier.StaffAsync("Yeni üye kaydı: " + user.FullName, "/User");

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız");
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }

        private async Task LoadFilterListsAsync()
        {
            ViewBag.Categories = await _categoryRepository.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
            ViewBag.Cities = await _cityRepository.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        }
    }
}
