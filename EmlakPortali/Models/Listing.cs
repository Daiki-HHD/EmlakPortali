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
        public string PhotoUrl { get; set; }       // kapak fotoğrafı (listelerde bu gösteriliyor)
        public List<ListingPhoto> Photos { get; set; } = new();   // ilanın bütün fotoğrafları

        // İlan detayında gösterdiğim ek bilgiler (emlak sitelerindeki alanlara bakarak ekledim)
        public int? NetSquareMeter { get; set; }   // SquareMeter brüt, bu net
        public int? BathroomCount { get; set; }
        public int? FloorCount { get; set; }       // binadaki toplam kat
        public string Heating { get; set; }        // ısıtma tipi
        public bool IsFurnished { get; set; }      // eşyalı mı
        public bool InSite { get; set; }           // site içerisinde mi
        public bool HasBalcony { get; set; }
        public bool HasParking { get; set; }
        public bool HasElevator { get; set; }
        public bool IsCreditEligible { get; set; } // krediye uygun mu
        [Precision(18, 0)]
        public decimal? Dues { get; set; }         // aidat
        public string DeedStatus { get; set; }     // tapu durumu
        public string UsageStatus { get; set; }    // boş, kiracılı, mülk sahibi
        public string FromWhom { get; set; }       // Sahibinden / Emlak Ofisinden
        public int ViewCount { get; set; }         // görüntülenme sayısı

        // İlişkiler (Foreign Key):
        // CategoryId veritabanındaki sütun, Category ise kodda ilan.Category.Name yazabilmem için (navigation property)
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public string UserId { get; set; }         // ilanı veren üye
        public AppUser User { get; set; }
    }
}
