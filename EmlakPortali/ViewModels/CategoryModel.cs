using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Kategori ekleme/düzenleme formunun modeli
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]   // boş bırakılırsa bu mesaj çıkar
        public string Name { get; set; }
    }
}
