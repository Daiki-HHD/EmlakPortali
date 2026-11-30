using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    // Listings tablosu, yani emlak ilanları. Projenin ana tablosu bu.
    // IsActive burada "ilan yayında mı" anlamında kullanılıyor:
    // üyenin verdiği ilan false (onay bekliyor) başlıyor, yönetici onaylayınca true oluyor.
    public class Listing : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ListingType { get; set; }   // Satılık / Kiralık

        [Precision(18, 0)]                         // fiyatı kuruşsuz tam sayı olarak tutuyorum
        public decimal Price { get; set; }

        public int SquareMeter { get; set; }
        public string RoomCount { get; set; }      // 3+1 gibi yazıldığı için string
        public int? Floor { get; set; }            // ? = boş bırakılabilir (arsada kat olmaz)
        public int? BuildingAge { get; set; }
        public string District { get; set; }       // İlçe / semt
        public string PhotoUrl { get; set; }       // wwwroot/listingPhotos içindeki dosya adı

        // İlişkiler (Foreign Key):
        // CategoryId veritabanındaki sütun, Category ise kodda ilan.Category.Name yazabilmem için (navigation property)
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public int UserId { get; set; }            // ilanı veren üye
        public User User { get; set; }
    }
}
