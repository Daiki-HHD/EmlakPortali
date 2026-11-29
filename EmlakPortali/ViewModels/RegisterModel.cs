using System.ComponentModel.DataAnnotations;
using EmlakPortali.Helpers;

namespace EmlakPortali.ViewModels
{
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
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string Phone { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        public string Password { get; set; }

        [Display(Name = "Parola Tekrar")]
        [Required(ErrorMessage = "Parola Tekrar Giriniz!")]
        [Compare("Password", ErrorMessage = "Parolalar Uyuşmuyor!")]
        public string PasswordConfirm { get; set; }

        [Display(Name = "Fotoğraf")]
        [ImageFile]
        public IFormFile PhotoFile { get; set; }
    }
}
