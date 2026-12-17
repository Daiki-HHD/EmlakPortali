using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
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
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Listing>().HasOne(x => x.Category).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.City).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Listing>().HasOne(x => x.User).WithMany().OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Favorite>().HasIndex(x => new { x.UserId, x.ListingId }).IsUnique();

            modelBuilder.Entity<Message>().HasOne(x => x.Sender).WithMany().OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Message>().HasOne(x => x.Receiver).WithMany().OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Seed();
        }
    }
}
