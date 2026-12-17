namespace EmlakPortali.Models
{
    // Bir ilanın birden fazla fotoğrafı olabiliyor (bire çok ilişki). En fazla 40 adet.
    public class ListingPhoto
    {
        public const int MaxPerListing = 40;

        public int Id { get; set; }
        public int ListingId { get; set; }
        public Listing Listing { get; set; }
        public string FileName { get; set; }   // wwwroot/listingPhotos içindeki dosya adı
        public DateTime Created { get; set; }
    }
}
