using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    // Veritabanı ilk oluşturulduğunda içine konacak hazır veriler
    public static class SeedData
    {
        // HasData ile eklenen veriler migration'ın içine yazılıyor (Update-Database ile tabloya ekleniyor)
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var date = new DateTime(2026, 11, 30);

            var categories = new[] { "Daire", "Rezidans", "Villa", "Müstakil Ev", "Arsa", "İşyeri" };
            modelBuilder.Entity<Category>().HasData(categories.Select((name, i) =>
                new Category { Id = i + 1, Name = name, IsActive = true, Created = date, Updated = date }));

            // Diğer iller yönetim panelindeki İller sayfasından (AJAX) eklenebilir
            var cities = new[] { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Kocaeli", "Muğla", "Eskişehir" };
            modelBuilder.Entity<City>().HasData(cities.Select((name, i) =>
                new City { Id = i + 1, Name = name, IsActive = true, Created = date, Updated = date }));

            // Sistem rolleri. Id ve ConcurrencyStamp sabit, yoksa her migration'da değişmiş görünürdü
            modelBuilder.Entity<AppRole>().HasData(AppRole.SystemRoles.Select((name, i) =>
                new AppRole { Id = (i + 1).ToString(), Name = name, NormalizedName = name.ToUpperInvariant(), ConcurrencyStamp = (i + 1).ToString() }));
        }

        // İlk yönetici hesabı. Program.cs'te uygulama açılırken çağırılıyor.
        // Parola hash'i her seferinde farklı üretildiği için HasData yerine UserManager ile ekliyorum.
        public static async Task SeedAdminAsync(UserManager<AppUser> userManager)
        {
            if (userManager.Users.Any()) return;   // tabloda kullanıcı varsa tekrar ekleme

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
