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

            // Diğer iller yönetim panelindeki İller sayfasından (AJAX) eklenir
            var cities = new[] { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Kocaeli", "Muğla", "Eskişehir" };
            modelBuilder.Entity<City>().HasData(cities.Select((name, i) =>
                new City { Id = i + 1, Name = name, IsActive = true, Created = date, Updated = date }));
        }

        // Parola hash'i her seferinde farklı üretildiği için yönetici HasData ile değil, uygulama açılışında eklenir
        public static void SeedAdmin(AppDbContext db)
        {
            if (db.Users.Any()) return;

            var admin = new User
            {
                FullName = "Site Yöneticisi",
                UserName = "admin",
                Email = "admin@emlakportali.com",
                Phone = "",
                Role = "Admin",
                PhotoUrl = "no-img.png",
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            admin.Password = new PasswordHasher<User>().HashPassword(admin, "Admin123");
            db.Users.Add(admin);
            db.SaveChanges();
        }
    }
}
