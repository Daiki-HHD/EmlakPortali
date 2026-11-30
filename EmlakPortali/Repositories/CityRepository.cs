using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    // İller için repository, metotlar GenericRepository'den geliyor
    public class CityRepository : GenericRepository<City>
    {
        public CityRepository(AppDbContext context) : base(context)
        {
        }
    }
}
