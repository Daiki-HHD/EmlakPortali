using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    // Emlak ilanı. IsActive = yönetici onayladı / yayında
    public class Listing : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ListingType { get; set; }   // Satılık / Kiralık

        [Precision(18, 0)]                         // TL fiyatı tam sayı tutulur
        public decimal Price { get; set; }

        public int SquareMeter { get; set; }
        public string RoomCount { get; set; }      // 3+1 gibi
        public int? Floor { get; set; }
        public int? BuildingAge { get; set; }
        public string District { get; set; }       // İlçe / semt
        public string PhotoUrl { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public int UserId { get; set; }            // İlanı veren üye
        public User User { get; set; }
    }
}
