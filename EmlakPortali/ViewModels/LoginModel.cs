using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Giriş (Login) formunun modeli
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        public string Password { get; set; }

        // İşaretlenirse tarayıcı kapansa bile oturum açık kalır (cookie kalıcı olur)
        [Display(Name = "Beni Hatırla")]
        public bool KeepMe { get; set; }
    }
}
