using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Kullanıcı listeleme ve düzenleme modeli.
    // Bilerek Password alanı koymadım, parola hash'i sayfaya hiç gönderilmiyor.
    public class UserModel : BaseModel
    {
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
        public string Phone { get; set; }

        [Display(Name = "Rol")]
        public string Role { get; set; }

        public string PhotoUrl { get; set; }
    }
}
