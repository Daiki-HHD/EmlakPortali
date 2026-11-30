using System.Security.Claims;
using AutoMapper;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Yönetim panelinin ana sayfası (istatistik kartları + son ilanlar).
    // [Authorize] = sadece giriş yapmış kişiler girebilir (rol fark etmez, üye de girebilir).
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;

        public AdminController(ListingRepository listingRepository, UserRepository userRepository, IMapper mapper)
        {
            _listingRepository = listingRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            // Yönetici tüm ilanları, üye sadece kendi ilanlarını görür.
            // Giriş yapan kişinin Id'sini cookie'deki NameIdentifier claim'inden alıyorum.
            var isAdmin = User.IsInRole("Admin");
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var listings = _listingRepository.Where(x => isAdmin || x.UserId == userId);

            var model = new DashboardModel
            {
                TotalListings = await listings.CountAsync(),
                ActiveListings = await listings.CountAsync(x => x.IsActive),
                ActiveUsers = await _userRepository.Where(x => x.IsActive).CountAsync(),
                // Include: ilanla birlikte kategori ve il bilgisini de getir (SQL'de JOIN)
                LastListings = _mapper.Map<List<ListingModel>>(await listings
                    .Include(x => x.Category).Include(x => x.City)
                    .OrderByDescending(x => x.Created).Take(5).ToListAsync())
            };
            return View(model);
        }
    }
}
