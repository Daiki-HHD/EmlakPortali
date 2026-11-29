using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        public string Name { get; set; }
    }
}
