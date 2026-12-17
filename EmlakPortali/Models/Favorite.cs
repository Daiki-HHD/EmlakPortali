namespace EmlakPortali.Models
{
    // Üyenin favorilerine eklediği ilan (üye - ilan çoka çok ilişkisi)
    public class Favorite
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public int ListingId { get; set; }
        public Listing Listing { get; set; }
        public DateTime Created { get; set; }
    }
}
