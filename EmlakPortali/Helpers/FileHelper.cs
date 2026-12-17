using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Helpers
{
    public static class FileHelper
    {
        public static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        public static async Task<string> SaveAsync(IFormFile file, string webRootPath, string folder)
        {
            var directory = Path.Combine(webRootPath, folder);
            Directory.CreateDirectory(directory);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }

        public static void Delete(string webRootPath, string folder, string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || fileName == "no-img.png") return;
            var path = Path.Combine(webRootPath, folder, Path.GetFileName(fileName));
            if (File.Exists(path)) File.Delete(path);
        }
    }

    public class ImageFileAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var files = value switch
            {
                IFormFile single => new[] { single },
                IEnumerable<IFormFile> many => many.ToArray(),
                _ => Array.Empty<IFormFile>()
            };
            foreach (var file in files)
            {
                if (!FileHelper.ImageExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                    return new ValidationResult("Sadece jpg, png veya webp dosyası yükleyebilirsiniz!");
                if (file.Length > 5 * 1024 * 1024)
                    return new ValidationResult("Her fotoğraf en fazla 5 MB olabilir!");
            }
            return ValidationResult.Success;
        }
    }
}
