using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Kullanıcı listeleme, düzenleme ve profil modeli.
    // Bilerek Password alanı koymadım, parola hash'i sayfaya hiç gönderilmiyor.
    public class UserModel
    {
        public string Id { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new();

        public string PhotoUrl { get; set; }
        public DateTime Created { get; set; }
    }
}
