using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    // Veritabanının koddaki karşılığı. Code-First olduğu için tabloları buradaki DbSet'lerden EF Core oluşturuyor.
    // Her DbSet bir tablo demek.
    public class AppDbContext : DbContext
    {
        public DbSet<Listing> Listings { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<User> Users { get; set; }

        // Bağlantı ayarları Program.cs'teki AddDbContext'ten geliyor
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        // Tablolar oluşturulurken ek ayarları burada yapıyorum
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Restrict: ilanı olan kategori, il veya üye silinemez.
            // Varsayılan Cascade olsaydı kategori silinince ona ait bütün ilanlar da silinirdi.
            modelBuilder.Entity<Listing>().HasOne(x => x.Category).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.City).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.User).WithMany().OnDelete(DeleteBehavior.Restrict);

            // Başlangıç verileri (kategoriler ve iller), SeedData.cs içinde
            modelBuilder.Seed();
        }
    }
}
