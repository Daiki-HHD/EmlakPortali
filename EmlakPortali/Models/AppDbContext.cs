using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    // Veritabanının koddaki karşılığı. Code-First olduğu için tabloları buradaki DbSet'lerden EF Core oluşturuyor.
    // IdentityDbContext'ten miras aldığım için kullanıcı ve rol tabloları (AspNet...) da otomatik geliyor.
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public DbSet<Listing> Listings { get; set; }
        public DbSet<ListingPhoto> ListingPhotos { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Message> Messages { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);   // Identity tablolarının ayarları

            // Restrict: ilanı olan kategori, il veya üye silinemez.
            modelBuilder.Entity<Listing>().HasOne(x => x.Category).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.City).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.User).WithMany().OnDelete(DeleteBehavior.Restrict);

            // Aynı üye aynı ilanı iki kere favoriye ekleyemesin
            modelBuilder.Entity<Favorite>().HasIndex(x => new { x.UserId, x.ListingId }).IsUnique();

            // Mesajda iki tane üye ilişkisi olduğu için SQL Server cascade'e izin vermiyor,
            // üye silinirken mesajlarını UserController'da ben siliyorum
            modelBuilder.Entity<Message>().HasOne(x => x.Sender).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Message>().HasOne(x => x.Receiver).WithMany().OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Seed();
        }
    }
}
