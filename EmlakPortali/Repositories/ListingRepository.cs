using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    // İlanlar için repository. Ekle/sil/güncelle gibi metotların hepsi GenericRepository'den miras geliyor.
    // İleride sadece ilanlara özel bir sorgu gerekirse buraya yazacağım.
    public class ListingRepository : GenericRepository<Listing>
    {
        public ListingRepository(AppDbContext context) : base(context)
        {
        }
    }
}
