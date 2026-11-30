using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // ViewModel'ler sayfaya gönderilen ve formdan gelen verinin kalıbı.
    // Entity (tablo) sınıflarını direkt View'a vermiyorum, araya ViewModel koyuyorum.
    // BaseModel, BaseEntity'nin karşılığı: ortak alanlar burada.
    public class BaseModel
    {
        public int Id { get; set; }

        [Display(Name = "Aktif")]   // Display: formda bu alanın etiketinde yazacak metin
        public bool IsActive { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}
