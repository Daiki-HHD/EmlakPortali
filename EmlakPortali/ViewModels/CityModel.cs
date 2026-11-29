using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class CityModel : BaseModel
    {
        [Display(Name = "İl Adı")]
        [Required(ErrorMessage = "İl Adı Giriniz!")]
        public string Name { get; set; }
    }
}
