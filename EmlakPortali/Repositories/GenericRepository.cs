using System.Linq.Expressions;
using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    // Repository deseni: veritabanı işlemlerini controller'dan ayırıp tek bir yerde topluyorum.
    // Generic (<T>) yazdığım için aynı kodu her tablo için tekrar yazmama gerek kalmadı.
    // T yerine Listing, Category, City veya User gelebilir.
    // "where T : class" = T sadece bir sınıf olabilir.
    public class GenericRepository<T> where T : class
    {
        public readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;   // hangi tabloyla çalışıyorsam o tablo

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        // Tablodaki bütün kayıtları getirir
        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        // Id'ye göre tek kayıt getirir, bulamazsa null döner
        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        // Yeni kayıt ekler. SaveChanges çağırılmadan veritabanına yazılmaz.
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        // Filtreli sorgu için. Örnek: Where(x => x.CategoryId == 3)
        // IQueryable döndüğü için arkasına .Include(), .OrderBy(), .Any() ekleyebiliyorum,
        // sorgu en son ToList/Any çağırıldığında SQL'e çevrilip çalışıyor.
        public IQueryable<T> Where(Expression<Func<T, bool>> expression)
        {
            return _dbSet.Where(expression);
        }
    }
}
