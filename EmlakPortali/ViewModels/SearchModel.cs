using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    // Genel arayüzdeki arama sayfası: üst kısım filtreler (adres satırından geliyor), alt kısım sonuçlar
    public class SearchModel
    {
        public const int PageSize = 12;

        public string Q { get; set; }
        public string ListingType { get; set; }
        public int? CategoryId { get; set; }
        public int? CityId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinSquareMeter { get; set; }
        public int? MaxSquareMeter { get; set; }
        public string RoomCount { get; set; }
        public bool IsFurnished { get; set; }
        public bool InSite { get; set; }
        public bool IsCreditEligible { get; set; }
        public string Sort { get; set; }
        public int Page { get; set; } = 1;

        public int TotalCount { get; set; }
        public int PageCount => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public List<Listing> Results { get; set; } = new();
    }
}
