using System.ComponentModel.DataAnnotations;
using EmlakPortali.Helpers;
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    // İlan formunun ve ilan listesinin modeli.
    // Doğrulama kuralları (Required, Range, StringLength) hem tarayıcıda (jQuery Validation)
    // hem de sunucuda (ModelState.IsValid) kontrol ediliyor.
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
        [Range(1, 999999999999, ErrorMessage = "Geçerli bir fiyat giriniz!")]   // Range: en az - en çok değer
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

        [Display(Name = "Net m²")]
        [Range(1, 1000000, ErrorMessage = "Geçerli bir metrekare giriniz!")]
        public int? NetSquareMeter { get; set; }

        [Display(Name = "Banyo Sayısı")]
        [Range(0, 20, ErrorMessage = "Geçerli bir sayı giriniz!")]
        public int? BathroomCount { get; set; }

        [Display(Name = "Binanın Kat Sayısı")]
        [Range(1, 200, ErrorMessage = "Geçerli bir sayı giriniz!")]
        public int? FloorCount { get; set; }

        [Display(Name = "Isıtma")]
        public string Heating { get; set; }

        [Display(Name = "Eşyalı")]
        public bool IsFurnished { get; set; }

        [Display(Name = "Site İçerisinde")]
        public bool InSite { get; set; }

        [Display(Name = "Balkon")]
        public bool HasBalcony { get; set; }

        [Display(Name = "Otopark")]
        public bool HasParking { get; set; }

        [Display(Name = "Asansör")]
        public bool HasElevator { get; set; }

        [Display(Name = "Krediye Uygun")]
        public bool IsCreditEligible { get; set; }

        [Display(Name = "Aidat (₺)")]
        [Range(0, 1000000, ErrorMessage = "Geçerli bir aidat giriniz!")]
        public decimal? Dues { get; set; }

        [Display(Name = "Tapu Durumu")]
        public string DeedStatus { get; set; }

        [Display(Name = "Kullanım Durumu")]
        public string UsageStatus { get; set; }

        [Display(Name = "Kimden")]
        public string FromWhom { get; set; }

        // Formdan yüklenen dosyalar. Tabloda yok, sadece formda var. En fazla 40 fotoğraf.
        // [ImageFile] benim yazdığım kontrol (Helpers/FileHelper.cs): sadece resim, her biri en fazla 5 MB
        [Display(Name = "Fotoğraflar (en fazla 40)")]
        [ImageFile]
        public List<IFormFile> PhotoFiles { get; set; }

        public string PhotoUrl { get; set; }
        public List<ListingPhoto> Photos { get; set; } = new();   // kayıtlı fotoğraflar
        public string UserId { get; set; }
        public int ViewCount { get; set; }

        // Listede göstermek için. AutoMapper isimden anlayıp Category.Name değerini CategoryName'e kendisi yazıyor.
        // City.Name -> CityName, User.FullName -> UserFullName de aynı şekilde.
        public string CategoryName { get; set; }
        public string CityName { get; set; }
        public string UserFullName { get; set; }
    }
}
