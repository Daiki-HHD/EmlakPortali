using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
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
