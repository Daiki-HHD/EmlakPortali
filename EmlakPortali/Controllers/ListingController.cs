using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Helpers;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    [Authorize]
    public class ListingController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly CityRepository _cityRepository;
        private readonly ListingPhotoRepository _photoRepository;
        private readonly Notifier _notifier;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly IWebHostEnvironment _env;

        public ListingController(ListingRepository listingRepository, CategoryRepository categoryRepository, CityRepository cityRepository,
            ListingPhotoRepository photoRepository, Notifier notifier, IMapper mapper, INotyfService notify, IWebHostEnvironment env)
        {
            _photoRepository = photoRepository;
            _notifier = notifier;
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _cityRepository = cityRepository;
            _mapper = mapper;
            _notify = notify;
            _env = env;
        }

        private bool IsAdmin => User.IsInRole(AppRole.Admin);
        private bool IsStaff => IsAdmin || User.IsInRole(AppRole.Moderator);
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        private const int MaxUploadBytes = 220_000_000;

        public async Task<IActionResult> Index(bool pending = false)
        {
            var isStaff = IsStaff;
            var userId = CurrentUserId;
            var listings = await _listingRepository.Where(x => (isStaff || x.UserId == userId) && (!pending || !x.IsActive))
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
        [RequestSizeLimit(MaxUploadBytes), RequestFormLimits(MultipartBodyLengthLimit = MaxUploadBytes)]
        public async Task<IActionResult> Add(ListingModel model)
        {
            CheckPhotoCount(model, 0);
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                return View(model);
            }

            var listing = new Listing { UserId = CurrentUserId, Created = DateTime.Now, PhotoUrl = "no-img.png" };
            await FillAsync(listing, model);
            await _listingRepository.AddAsync(listing);
            await NotifyIfPendingAsync(listing, "Onay bekleyen yeni ilan: ");
            _notify.Success(listing.IsActive ? "İlan Eklendi." : "İlanınız alındı, yönetici onayından sonra yayınlanacaktır.");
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
        [RequestSizeLimit(MaxUploadBytes), RequestFormLimits(MultipartBodyLengthLimit = MaxUploadBytes)]
        public async Task<IActionResult> Update(ListingModel model)
        {
            var listing = await GetOwnedAsync(model.Id);
            if (listing == null) return NotFound();
            CheckPhotoCount(model, listing.Photos.Count);
            if (!ModelState.IsValid)
            {
                model.PhotoUrl = listing.PhotoUrl;
                model.Photos = listing.Photos;
                await LoadSelectListsAsync();
                return View(model);
            }

            await FillAsync(listing, model);
            await _listingRepository.UpdateAsync(listing);
            await NotifyIfPendingAsync(listing, "Güncellenen ilan onay bekliyor: ");
            _notify.Success(listing.IsActive ? "İlan Güncellendi." : "İlanınız güncellendi, yönetici onayından sonra yayınlanacaktır.");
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
            var files = listing.Photos.Select(x => x.FileName).Append(listing.PhotoUrl).Distinct().ToList();
            await _listingRepository.DeleteAsync(listing.Id);
            foreach (var file in files) FileHelper.Delete(_env.WebRootPath, "listingPhotos", file);
            await _notifier.PendingCountAsync();
            _notify.Success("İlan Silindi.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = AppRole.Staff)]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var listing = await _listingRepository.GetByIdAsync(id);
            if (listing == null) return Json(new { status = false, message = "İlan bulunamadı!" });

            listing.IsActive = !listing.IsActive;
            listing.Updated = DateTime.Now;
            await _listingRepository.UpdateAsync(listing);
            await _notifier.PendingCountAsync();
            if (listing.UserId != CurrentUserId && listing.IsActive)
                await _notifier.UserAsync(listing.UserId, "İlanınız yayınlandı: " + listing.Title, Url.Action("Detail", "Home", new { id }));
            return Json(new { status = true, isActive = listing.IsActive, message = listing.IsActive ? "İlan yayına alındı." : "İlan yayından kaldırıldı." });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            var photo = await _photoRepository.GetByIdAsync(id);
            if (photo == null) return NotFound();
            var listing = await GetOwnedAsync(photo.ListingId);
            if (listing == null) return NotFound();

            await _photoRepository.DeleteAsync(id);
            FileHelper.Delete(_env.WebRootPath, "listingPhotos", photo.FileName);
            if (listing.PhotoUrl == photo.FileName)
            {
                var next = await _photoRepository.Where(x => x.ListingId == listing.Id).OrderBy(x => x.Id).FirstOrDefaultAsync();
                listing.PhotoUrl = next?.FileName ?? "no-img.png";
                await _listingRepository.UpdateAsync(listing);
            }
            return Json(new { status = true, cover = listing.PhotoUrl });
        }

        [HttpPost]
        public async Task<IActionResult> SetCover(int id)
        {
            var photo = await _photoRepository.GetByIdAsync(id);
            if (photo == null) return NotFound();
            var listing = await GetOwnedAsync(photo.ListingId);
            if (listing == null) return NotFound();

            listing.PhotoUrl = photo.FileName;
            await _listingRepository.UpdateAsync(listing);
            return Json(new { status = true, cover = listing.PhotoUrl });
        }

        private async Task<Listing> GetOwnedAsync(int id)
        {
            var listing = await _listingRepository.Where(x => x.Id == id).Include(x => x.Photos).FirstOrDefaultAsync();
            return listing != null && (IsAdmin || listing.UserId == CurrentUserId) ? listing : null;
        }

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
            listing.NetSquareMeter = model.NetSquareMeter;
            listing.BathroomCount = model.BathroomCount;
            listing.FloorCount = model.FloorCount;
            listing.Heating = model.Heating;
            listing.IsFurnished = model.IsFurnished;
            listing.InSite = model.InSite;
            listing.HasBalcony = model.HasBalcony;
            listing.HasParking = model.HasParking;
            listing.HasElevator = model.HasElevator;
            listing.IsCreditEligible = model.IsCreditEligible;
            listing.Dues = model.Dues;
            listing.DeedStatus = model.DeedStatus;
            listing.UsageStatus = model.UsageStatus;
            listing.FromWhom = model.FromWhom;
            listing.IsActive = IsAdmin && model.IsActive;
            listing.Updated = DateTime.Now;
            foreach (var file in model.PhotoFiles ?? new())
            {
                var fileName = await FileHelper.SaveAsync(file, _env.WebRootPath, "listingPhotos");
                listing.Photos.Add(new ListingPhoto { FileName = fileName, Created = DateTime.Now });
                if (listing.PhotoUrl == "no-img.png") listing.PhotoUrl = fileName;
            }
        }

        private void CheckPhotoCount(ListingModel model, int existing)
        {
            if (existing + (model.PhotoFiles?.Count ?? 0) > ListingPhoto.MaxPerListing)
                ModelState.AddModelError("PhotoFiles", $"Bir ilana en fazla {ListingPhoto.MaxPerListing} fotoğraf eklenebilir!");
        }

        private async Task NotifyIfPendingAsync(Listing listing, string text)
        {
            if (listing.IsActive) await _notifier.PendingCountAsync();
            else await _notifier.StaffAsync(text + listing.Title, "/Listing?pending=true");
        }

        private async Task LoadSelectListsAsync()
        {
            ViewBag.Categories = new SelectList(await _categoryRepository.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
            ViewBag.Cities = new SelectList(await _cityRepository.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        }
    }
}
