using AspNetCoreHero.ToastNotification.Abstractions;
using EmlakPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Rol (yetki) yönetimi. Roller burada ekleniyor/siliniyor, kullanıcıya atama Kullanıcılar > Düzenle sayfasında.
    [Authorize(Roles = AppRole.Admin)]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly INotyfService _notyf;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _notyf = notyf;
        }

        // Model: rol adı -> o roldeki kullanıcı sayısı
        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(x => x.Name).ToListAsync();
            var counts = new Dictionary<string, int>();
            foreach (var role in roles)
                counts[role.Name] = (await _userManager.GetUsersInRoleAsync(role.Name)).Count;
            return View(counts);
        }

        [HttpPost]
        public async Task<IActionResult> Add(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Contains(','))
            {
                _notyf.Error("Geçerli bir rol adı giriniz!");
                return RedirectToAction("Index");
            }
            var result = await _roleManager.CreateAsync(new AppRole { Name = name.Trim() });
            if (result.Succeeded) _notyf.Success("Rol Eklendi.");
            else _notyf.Error(result.Errors.First().Description);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string name)
        {
            var role = await _roleManager.FindByNameAsync(name);
            if (role == null) return NotFound();

            if (AppRole.SystemRoles.Contains(role.Name))
                _notyf.Error("Sistem rolleri silinemez!");
            else if ((await _userManager.GetUsersInRoleAsync(role.Name)).Count > 0)
                _notyf.Error("Bu role atanmış kullanıcılar var, önce atamayı kaldırın!");
            else
            {
                await _roleManager.DeleteAsync(role);
                _notyf.Success("Rol Silindi.");
            }
            return RedirectToAction("Index");
        }
    }
}
