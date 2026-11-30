namespace EmlakPortali.Models
{
    // Users tablosu. Hem üyeler hem yöneticiler burada, Role alanı ile ayırıyorum.
    public class User : BaseEntity
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }   // parolanın kendisi değil hash'i tutuluyor (PasswordHasher)
        public string Role { get; set; }       // "Admin" veya "Uye"
        public string PhotoUrl { get; set; }   // wwwroot/userPhotos içindeki dosya adı
    }
}
