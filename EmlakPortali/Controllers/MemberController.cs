using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Helpers;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Üye sayfaları: favoriler, mesajlar, profil ve parola değiştirme
    [Authorize]
    public class MemberController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly MessageRepository _messageRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly Notifier _notifier;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;

        public MemberController(ListingRepository listingRepository, FavoriteRepository favoriteRepository, MessageRepository messageRepository,
            UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, Notifier notifier, IMapper mapper,
            INotyfService notyf, IWebHostEnvironment env)
        {
            _listingRepository = listingRepository;
            _favoriteRepository = favoriteRepository;
            _messageRepository = messageRepository;
            _userManager = userManager;
            _signInManager = signInManager;
            _notifier = notifier;
            _mapper = mapper;
            _notyf = notyf;
            _env = env;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        public async Task<IActionResult> Favorites()
        {
            var userId = CurrentUserId;
            var favorites = await _favoriteRepository.Where(x => x.UserId == userId && x.Listing.IsActive)
                .Include(x => x.Listing).ThenInclude(x => x.City)
                .Include(x => x.Listing).ThenInclude(x => x.Category)
                .Include(x => x.Listing).ThenInclude(x => x.Photos)
                .OrderByDescending(x => x.Created).ToListAsync();
            return View(favorites.Select(x => x.Listing).ToList());
        }

        // AJAX: kalp düğmesi. Favorideyse çıkarır, değilse ekler.
        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            var userId = CurrentUserId;
            var favorite = await _favoriteRepository.Where(x => x.UserId == userId && x.ListingId == id).FirstOrDefaultAsync();
            if (favorite != null)
            {
                await _favoriteRepository.DeleteAsync(favorite.Id);
                return Json(new { isFavorite = false });
            }
            if (!await _listingRepository.Where(x => x.Id == id && x.IsActive).AnyAsync()) return NotFound();
            await _favoriteRepository.AddAsync(new Favorite { UserId = userId, ListingId = id, Created = DateTime.Now });
            return Json(new { isFavorite = true });
        }

        // Konuşma listesi: her ilan + karşı taraf için bir satır
        public async Task<IActionResult> Messages()
        {
            var userId = CurrentUserId;
            var messages = await _messageRepository.Where(x => x.SenderId == userId || x.ReceiverId == userId)
                .Include(x => x.Listing).Include(x => x.Sender).Include(x => x.Receiver)
                .OrderByDescending(x => x.Created).ToListAsync();
            var threads = messages.GroupBy(x => new { x.ListingId, Other = x.SenderId == userId ? x.ReceiverId : x.SenderId })
                .Select(g => g.ToList()).ToList();
            ViewBag.UserId = userId;
            return View(threads);
        }

        public async Task<IActionResult> Conversation(int listingId, string userId)
        {
            var messages = await ThreadAsync(listingId, userId);
            if (messages.Count == 0) return NotFound();

            // Bana gelenleri okundu yapıyorum
            var me = CurrentUserId;
            await _messageRepository.Where(x => x.ListingId == listingId && x.SenderId == userId && x.ReceiverId == me && !x.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));

            ViewBag.UserId = me;
            ViewBag.Other = await _userManager.FindByIdAsync(userId);
            return View(messages);
        }

        // Mesaj gönderme. receiverId boşsa mesaj ilan sahibine gider.
        [HttpPost]
        public async Task<IActionResult> Send(int listingId, string receiverId, string text)
        {
            var me = CurrentUserId;
            var listing = await _listingRepository.GetByIdAsync(listingId);
            if (listing == null) return NotFound();
            receiverId ??= listing.UserId;

            // Yetki kontrolü: ya ilan sahibine yazılıyor, ya da daha önce yazışılan birine cevap veriliyor
            var toOwner = receiverId == listing.UserId && listing.IsActive;
            var replying = (await ThreadAsync(listingId, receiverId)).Count > 0;
            if (receiverId == me || (!toOwner && !replying)) return Forbid();

            if (string.IsNullOrWhiteSpace(text) || text.Length > 1000)
            {
                _notyf.Error("Mesaj boş olamaz ve en fazla 1000 karakter olabilir!");
                return RedirectToAction("Detail", "Home", new { id = listingId });
            }

            await _messageRepository.AddAsync(new Message { ListingId = listingId, SenderId = me, ReceiverId = receiverId, Text = text.Trim(), Created = DateTime.Now });
            await _notifier.UserAsync(receiverId, "Yeni mesajınız var: " + listing.Title,
                Url.Action("Conversation", new { listingId, userId = me }));
            _notyf.Success("Mesajınız gönderildi.");
            return RedirectToAction("Conversation", new { listingId, userId = receiverId });
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Profile(UserModel model, [ImageFile] IFormFile photoFile)
        {
            var user = await _userManager.GetUserAsync(User);   // formdaki Id'ye güvenmiyorum, giriş yapan kim ise o
            model.UserName = user.UserName;
            model.PhotoUrl = user.PhotoUrl;
            ModelState.Remove(nameof(model.Id));
            if (!ModelState.IsValid) return View(model);

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.Updated = DateTime.Now;
            var oldPhoto = user.PhotoUrl;
            if (photoFile != null) user.PhotoUrl = await FileHelper.SaveAsync(photoFile, _env.WebRootPath, "userPhotos");

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
                return View(model);
            }
            if (photoFile != null) FileHelper.Delete(_env.WebRootPath, "userPhotos", oldPhoto);
            await _signInManager.RefreshSignInAsync(user);   // üst menüdeki ad ve fotoğraf güncellensin
            _notyf.Success("Profiliniz güncellendi.");
            return RedirectToAction("Profile");
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
                return View(model);
            }
            await _signInManager.RefreshSignInAsync(user);
            _notyf.Success("Parolanız değiştirildi.");
            return RedirectToAction("Profile");
        }

        private async Task<List<Message>> ThreadAsync(int listingId, string otherId)
        {
            var me = CurrentUserId;
            return await _messageRepository.Where(x => x.ListingId == listingId &&
                    ((x.SenderId == me && x.ReceiverId == otherId) || (x.SenderId == otherId && x.ReceiverId == me)))
                .Include(x => x.Listing).OrderBy(x => x.Created).ToListAsync();
        }
    }
}
