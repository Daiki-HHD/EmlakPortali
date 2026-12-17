using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public class Listing : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ListingType { get; set; }

        [Precision(18, 0)]
        public decimal Price { get; set; }

        public int SquareMeter { get; set; }
        public string RoomCount { get; set; }
        public int? Floor { get; set; }
        public int? BuildingAge { get; set; }
        public string District { get; set; }
        public string PhotoUrl { get; set; }
        public List<ListingPhoto> Photos { get; set; } = new();

        public int? NetSquareMeter { get; set; }
        public int? BathroomCount { get; set; }
        public int? FloorCount { get; set; }
        public string Heating { get; set; }
        public bool IsFurnished { get; set; }
        public bool InSite { get; set; }
        public bool HasBalcony { get; set; }
        public bool HasParking { get; set; }
        public bool HasElevator { get; set; }
        public bool IsCreditEligible { get; set; }
        [Precision(18, 0)]
        public decimal? Dues { get; set; }
        public string DeedStatus { get; set; }
        public string UsageStatus { get; set; }
        public string FromWhom { get; set; }
        public int ViewCount { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
