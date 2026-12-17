using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut Parolayı Giriniz!")]
        public string CurrentPassword { get; set; }

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni Parolayı Giriniz!")]
        public string NewPassword { get; set; }

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni Parolayı Tekrar Giriniz!")]
        [Compare("NewPassword", ErrorMessage = "Parolalar Uyuşmuyor!")]
        public string NewPasswordConfirm { get; set; }
    }
}
