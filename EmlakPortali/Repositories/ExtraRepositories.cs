using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    // Fotoğraf, favori ve mesaj tabloları için repository'ler, metotlar GenericRepository'den geliyor
    public class ListingPhotoRepository : GenericRepository<ListingPhoto>
    {
        public ListingPhotoRepository(AppDbContext context) : base(context) { }
    }

    public class FavoriteRepository : GenericRepository<Favorite>
    {
        public FavoriteRepository(AppDbContext context) : base(context) { }
    }

    public class MessageRepository : GenericRepository<Message>
    {
        public MessageRepository(AppDbContext context) : base(context) { }
    }
}
