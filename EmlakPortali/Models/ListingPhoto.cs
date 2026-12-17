namespace EmlakPortali.Models
{
    public class ListingPhoto
    {
        public const int MaxPerListing = 40;

        public int Id { get; set; }
        public int ListingId { get; set; }
        public Listing Listing { get; set; }
        public string FileName { get; set; }
        public DateTime Created { get; set; }
    }
}
