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
        }

        // İlk yönetici hesabı. Program.cs'te uygulama açılırken çağırılıyor.
        // Bunu HasData ile eklemedim çünkü parola hash'i her seferinde farklı üretiliyor,
        // migration'a koysaydım her Add-Migration'da değişiklik var sanılırdı.
        public static void SeedAdmin(AppDbContext db)
        {
            if (db.Users.Any()) return;   // tabloda kullanıcı varsa tekrar ekleme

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
