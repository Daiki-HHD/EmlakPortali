using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    // Kullanıcılar için repository, metotlar GenericRepository'den geliyor
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
    }
}
