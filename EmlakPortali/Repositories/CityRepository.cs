using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class CityRepository : GenericRepository<City>
    {
        public CityRepository(AppDbContext context) : base(context)
        {
        }
    }
}
