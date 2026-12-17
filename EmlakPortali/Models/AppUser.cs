using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Models
{
    // Kullanıcı tablosu (AspNetUsers). Identity'nin hazır alanlarına (UserName, Email, PhoneNumber, parola hash'i)
    // kendi alanlarımı ekledim. Id string tipinde, Identity'nin varsayılanı.
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public string PhotoUrl { get; set; }
        public bool IsActive { get; set; }      // pasif üye giriş yapamaz
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}
