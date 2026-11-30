using System.ComponentModel.DataAnnotations;
using EmlakPortali.Helpers;

namespace EmlakPortali.ViewModels
{
    // Üye olma formunun modeli. Yönetici panelinden kullanıcı eklerken de bunu kullanıyorum.
    public class RegisterModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]   // e-posta formatında mı kontrolü
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string Phone { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        public string Password { get; set; }

        // Bu alan tabloda yok, sadece formda var. Compare ile Password alanıyla aynı mı diye bakılıyor.
        [Display(Name = "Parola Tekrar")]
        [Required(ErrorMessage = "Parola Tekrar Giriniz!")]
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]
        public string PasswordConfirm { get; set; }

        [Display(Name = "Fotoğraf")]
        [ImageFile]
        public IFormFile PhotoFile { get; set; }
    }
}
