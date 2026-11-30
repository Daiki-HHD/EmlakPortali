using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Helpers
{
    // Fotoğraf kaydetme işini ilan ve kullanıcı ekranlarında tekrar tekrar yazmamak için buraya aldım
    public static class FileHelper
    {
        public static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        // Dosyayı wwwroot/<folder> içine kaydeder ve dosya adını döner.
        // Dosya adını Guid ile rastgele veriyorum, böylece iki kişi aynı isimde dosya yüklerse birbirinin üstüne yazmaz.
        public static async Task<string> SaveAsync(IFormFile file, string webRootPath, string folder)
        {
            var directory = Path.Combine(webRootPath, folder);
            Directory.CreateDirectory(directory);   // klasör yoksa oluştur
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }
    }

    // Kendi yazdığım doğrulama attribute'u. ViewModel'de [ImageFile] diye kullanıyorum.
    // Yüklenen dosya sadece resim (jpg, png, webp) ve en fazla 5 MB olabilir.
    // Böylece biri resim yerine .exe gibi bir dosya yükleyemiyor.
    public class ImageFileAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is not IFormFile file) return ValidationResult.Success;   // dosya seçilmediyse sorun yok (zorunlu değil)
            if (!FileHelper.ImageExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                return new ValidationResult("Sadece jpg, png veya webp dosyası yükleyebilirsiniz!");
            if (file.Length > 5 * 1024 * 1024)
                return new ValidationResult("Dosya boyutu en fazla 5 MB olabilir!");
            return ValidationResult.Success;
        }
    }
}
