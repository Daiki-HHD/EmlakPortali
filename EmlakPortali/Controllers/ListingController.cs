using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Helpers;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // İlan işlemleri. Giriş yapan herkes girebilir ama:
    // - Yönetici bütün ilanları görür ve yönetir.
    // - Üye sadece kendi ilanlarını görür, düzenler, siler.
    // - Üyenin eklediği veya düzenlediği ilan yönetici onayına düşer (IsActive = false).
    [Authorize]
    public class ListingController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly CityRepository _cityRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly IWebHostEnvironment _env;

        public ListingController(ListingRepository listingRepository, CategoryRepository categoryRepository, CityRepository cityRepository,
            IMapper mapper, INotyfService notify, IWebHostEnvironment env)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _cityRepository = cityRepository;
            _mapper = mapper;
            _notify = notify;
            _env = env;
        }

        // Her yerde tekrar yazmamak için kısayollar: giriş yapan kişi admin mi, Id'si ne
        private bool IsAdmin => User.IsInRole("Admin");
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        public async Task<IActionResult> Index()
        {
            var isAdmin = IsAdmin;
            var userId = CurrentUserId;
            // Admin ise hepsi, değilse sadece UserId'si kendisi olan ilanlar.
            // Include ile kategori, il ve ilan sahibi bilgisi de geliyor (listede adlarını göstermek için).
            var listings = await _listingRepository.Where(x => isAdmin || x.UserId == userId)
                .Include(x => x.Category).Include(x => x.City).Include(x => x.User)
                .OrderByDescending(x => x.Created)
                .ToListAsync();
            return View(_mapper.Map<List<ListingModel>>(listings));
        }

        public async Task<IActionResult> Add()
        {
            await LoadSelectListsAsync();
            return View(new ListingModel { ListingType = "Satılık", IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Add(ListingModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();   // form geri dönünce açılır listeler boş kalmasın
                return View(model);
            }

            // İlanın sahibini formdan değil cookie'den alıyorum, böylece kimse başkası adına ilan veremez
            var listing = new Listing { UserId = CurrentUserId, Created = DateTime.Now, PhotoUrl = "no-img.png" };
            await FillAsync(listing, model);
            await _listingRepository.AddAsync(listing);
            _notify.Success(IsAdmin ? "İlan Eklendi." : "İlanınız alındı, yönetici onayından sonra yayınlanacaktır.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var listing = await GetOwnedAsync(id);
            if (listing == null) return NotFound();
            await LoadSelectListsAsync();
            return View(_mapper.Map<ListingModel>(listing));
        }

        [HttpPost]
        public async Task<IActionResult> Update(ListingModel model)
        {
            var listing = await GetOwnedAsync(model.Id);
            if (listing == null) return NotFound();
            if (!ModelState.IsValid)
            {
                model.PhotoUrl = listing.PhotoUrl;   // hata olursa mevcut fotoğraf formda görünmeye devam etsin
                await LoadSelectListsAsync();
                return View(model);
            }

            await FillAsync(listing, model);
            await _listingRepository.UpdateAsync(listing);
            _notify.Success(IsAdmin ? "İlan Güncellendi." : "İlanınız güncellendi, yönetici onayından sonra yayınlanacaktır.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var listing = await GetOwnedAsync(id);
            if (listing == null) return NotFound();
            return View(_mapper.Map<ListingModel>(listing));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ListingModel model)
        {
            var listing = await GetOwnedAsync(model.Id);
            if (listing == null) return NotFound();
            await _listingRepository.DeleteAsync(listing.Id);
            _notify.Success("İlan Silindi.");
            return RedirectToAction("Index");
        }

        // AJAX: yönetici ilan listesinde düğmeye basınca ilanı yayına alır / yayından kaldırır.
        // Sayfa yenilenmiyor, JSON cevap dönüyor, JavaScript sadece düğmeyi değiştiriyor (Views/Listing/Index.cshtml).
        // Controller'ın üstünde [Authorize] var ama bu metoda ayrıca Roles = "Admin" ekledim, üye çağıramaz.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var listing = await _listingRepository.GetByIdAsync(id);
            if (listing == null) return Json(new { status = false, message = "İlan bulunamadı!" });

            listing.IsActive = !listing.IsActive;   // true ise false, false ise true yap
            listing.Updated = DateTime.Now;
            await _listingRepository.UpdateAsync(listing);
            return Json(new { status = true, isActive = listing.IsActive, message = listing.IsActive ? "İlan yayına alındı." : "İlan yayından kaldırıldı." });
        }

        // İlanı getirir. İlan yoksa veya başka bir üyeye aitse null döner (controller'da 404 veriyorum).
        // Bunu yazmasaydım üye adres çubuğuna /Listing/Update/5 yazıp başkasının ilanını düzenleyebilirdi.
        private async Task<Listing> GetOwnedAsync(int id)
        {
            var listing = await _listingRepository.GetByIdAsync(id);
            return listing != null && (IsAdmin || listing.UserId == CurrentUserId) ? listing : null;
        }

        // Formdan gelen değerleri ilana tek tek aktarıyorum (Add ve Update ikisi de bunu kullanıyor)
        private async Task FillAsync(Listing listing, ListingModel model)
        {
            listing.Title = model.Title;
            listing.Description = model.Description;
            listing.ListingType = model.ListingType;
            listing.Price = model.Price;
            listing.SquareMeter = model.SquareMeter;
            listing.RoomCount = model.RoomCount;
            listing.Floor = model.Floor;
            listing.BuildingAge = model.BuildingAge;
            listing.District = model.District;
            listing.CategoryId = model.CategoryId;
            listing.CityId = model.CityId;
            // Sadece admin yayına alabilir. Üye ise formda ne gönderirse göndersin false (onay bekliyor) olur.
            listing.IsActive = IsAdmin && model.IsActive;
            listing.Updated = DateTime.Now;
            // Yeni fotoğraf seçildiyse kaydet, seçilmediyse eski fotoğraf kalsın
            if (model.PhotoFile != null)
                listing.PhotoUrl = await FileHelper.SaveAsync(model.PhotoFile, _env.WebRootPath, "listingPhotos");
        }

        // Formdaki Kategori ve İl açılır listeleri için. Sadece aktif olanlar gösteriliyor.
        // SelectList(liste, değer alanı, görünen alan)
        private async Task LoadSelectListsAsync()
        {
            ViewBag.Categories = new SelectList(await _categoryRepository.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
            ViewBag.Cities = new SelectList(await _cityRepository.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        }
    }
}
