using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class ListingRepository : GenericRepository<Listing>
    {
        public ListingRepository(AppDbContext context) : base(context)
        {
        }
    }
}
