namespace EmlakPortali.Models
{
    // Bütün tablolarda ortak olan alanları burada topladım.
    // Diğer tablolar (Listing, Category, City, User) bu sınıftan miras alıyor,
    // böylece Id, IsActive, Created, Updated alanlarını her sınıfa tekrar yazmadım.
    public class BaseEntity
    {
        public int Id { get; set; }               // Primary Key (EF Core "Id" adını otomatik anahtar yapar)
        public bool IsActive { get; set; }        // kayıt aktif mi / pasif mi
        public DateTime Created { get; set; }     // eklenme tarihi
        public DateTime Updated { get; set; }     // son güncellenme tarihi
    }
}
