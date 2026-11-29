using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Listing> Listings { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // İlanı olan kategori, il veya üye silinemez (ilanlar kaybolmasın)
            modelBuilder.Entity<Listing>().HasOne(x => x.Category).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.City).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.User).WithMany().OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Seed();
        }
    }
}
