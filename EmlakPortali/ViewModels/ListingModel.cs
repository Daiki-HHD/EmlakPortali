using System.ComponentModel.DataAnnotations;
using EmlakPortali.Helpers;

namespace EmlakPortali.ViewModels
{
    public class ListingModel : BaseModel
    {
        [Display(Name = "İlan Başlığı")]
        [Required(ErrorMessage = "İlan Başlığı Giriniz!")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir!")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama Giriniz!")]
        public string Description { get; set; }

        [Display(Name = "İlan Tipi")]
        [Required(ErrorMessage = "İlan Tipi Seçiniz!")]
        public string ListingType { get; set; }

        [Display(Name = "Fiyat (₺)")]
        [Required(ErrorMessage = "Fiyat Giriniz!")]
        [Range(1, 999999999999, ErrorMessage = "Geçerli bir fiyat giriniz!")]
        public decimal Price { get; set; }

        [Display(Name = "Metrekare (m²)")]
        [Required(ErrorMessage = "Metrekare Giriniz!")]
        [Range(1, 1000000, ErrorMessage = "Geçerli bir metrekare giriniz!")]
        public int SquareMeter { get; set; }

        [Display(Name = "Oda Sayısı")]
        public string RoomCount { get; set; }

        [Display(Name = "Bulunduğu Kat")]
        public int? Floor { get; set; }

        [Display(Name = "Bina Yaşı")]
        [Range(0, 200, ErrorMessage = "Geçerli bir bina yaşı giriniz!")]
        public int? BuildingAge { get; set; }

        [Display(Name = "İlçe / Semt")]
        [Required(ErrorMessage = "İlçe / Semt Giriniz!")]
        public string District { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        [Display(Name = "İl")]
        [Required(ErrorMessage = "İl Seçiniz!")]
        public int CityId { get; set; }

        [Display(Name = "Fotoğraf")]
        [ImageFile]
        public IFormFile PhotoFile { get; set; }

        public string PhotoUrl { get; set; }
        public int UserId { get; set; }

        // Listelemede gösterilir; AutoMapper Category.Name -> CategoryName şeklinde otomatik doldurur
        public string CategoryName { get; set; }
        public string CityName { get; set; }
        public string UserFullName { get; set; }
    }
}
