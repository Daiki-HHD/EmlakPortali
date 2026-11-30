using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // İl modeli. İller sayfası AJAX ile çalıştığı için bu model JSON olarak gidip geliyor.
    public class CityModel : BaseModel
    {
        [Display(Name = "İl Adı")]
        [Required(ErrorMessage = "İl Adı Giriniz!")]
        public string Name { get; set; }
    }
}
