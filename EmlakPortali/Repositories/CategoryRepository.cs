using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    // Kategoriler için repository, metotlar GenericRepository'den geliyor
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}
