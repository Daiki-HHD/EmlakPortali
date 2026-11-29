using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Helpers
{
    public static class FileHelper
    {
        public static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        // Dosyayı wwwroot/<folder> içine benzersiz bir adla kaydeder ve dosya adını döner
        public static async Task<string> SaveAsync(IFormFile file, string webRootPath, string folder)
        {
            var directory = Path.Combine(webRootPath, folder);
            Directory.CreateDirectory(directory);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }
    }

    // Yüklenen dosya sadece resim (jpg, png, webp) ve en fazla 5 MB olabilir
    public class ImageFileAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is not IFormFile file) return ValidationResult.Success;
            if (!FileHelper.ImageExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                return new ValidationResult("Sadece jpg, png veya webp dosyası yükleyebilirsiniz!");
            if (file.Length > 5 * 1024 * 1024)
                return new ValidationResult("Dosya boyutu en fazla 5 MB olabilir!");
            return ValidationResult.Success;
        }
    }
}
