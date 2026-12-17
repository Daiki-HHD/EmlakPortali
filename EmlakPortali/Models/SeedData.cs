using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var date = new DateTime(2026, 11, 30);

            var categories = new[] { "Daire", "Rezidans", "Villa", "Müstakil Ev", "Arsa", "İşyeri" };
            modelBuilder.Entity<Category>().HasData(categories.Select((name, i) =>
                new Category { Id = i + 1, Name = name, IsActive = true, Created = date, Updated = date }));

            var cities = new[] { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Kocaeli", "Muğla", "Eskişehir" };
            modelBuilder.Entity<City>().HasData(cities.Select((name, i) =>
                new City { Id = i + 1, Name = name, IsActive = true, Created = date, Updated = date }));

            modelBuilder.Entity<AppRole>().HasData(AppRole.SystemRoles.Select((name, i) =>
                new AppRole { Id = (i + 1).ToString(), Name = name, NormalizedName = name.ToUpperInvariant(), ConcurrencyStamp = (i + 1).ToString() }));
        }

        public static async Task SeedAdminAsync(UserManager<AppUser> userManager)
        {
            if (userManager.Users.Any()) return;

            var admin = new AppUser
            {
                FullName = "Site Yöneticisi",
                UserName = "admin",
                Email = "admin@emlakportali.com",
                PhotoUrl = "no-img.png",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            var result = await userManager.CreateAsync(admin, "Admin123");
            if (result.Succeeded) await userManager.AddToRoleAsync(admin, AppRole.Admin);
        }
    }
}
