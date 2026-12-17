using AutoMapper;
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
    // Yönetim panelinin ana sayfası (istatistik kartları + son ilanlar). Sadece yönetici ve moderatör girebilir.
    [Authorize(Roles = AppRole.Staff)]
    public class AdminController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public AdminController(ListingRepository listingRepository, UserManager<AppUser> userManager, IMapper mapper)
        {
            _listingRepository = listingRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var listings = _listingRepository.Where(x => true);
            ViewBag.OnlineCount = GeneralHub.OnlineCount;

            var model = new DashboardModel
            {
                TotalListings = await listings.CountAsync(),
                ActiveListings = await listings.CountAsync(x => x.IsActive),
                ActiveUsers = await _userManager.Users.CountAsync(x => x.IsActive),
                // Include: ilanla birlikte kategori ve il bilgisini de getir (SQL'de JOIN)
                LastListings = _mapper.Map<List<ListingModel>>(await listings
                    .Include(x => x.Category).Include(x => x.City)
                    .OrderByDescending(x => x.Created).Take(5).ToListAsync())
            };
            return View(model);
        }
    }
}
