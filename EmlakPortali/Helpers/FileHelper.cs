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

        // İlan silinince veya fotoğraf kaldırılınca dosyayı diskten de siliyorum
        public static void Delete(string webRootPath, string folder, string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || fileName == "no-img.png") return;
            var path = Path.Combine(webRootPath, folder, Path.GetFileName(fileName));
            if (File.Exists(path)) File.Delete(path);
        }
    }

    // Kendi yazdığım doğrulama attribute'u. ViewModel'de [ImageFile] diye kullanıyorum.
    // Yüklenen dosya sadece resim (jpg, png, webp) ve en fazla 5 MB olabilir.
    // Böylece biri resim yerine .exe gibi bir dosya yükleyemiyor.
    public class ImageFileAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Tek dosya da dosya listesi (çoklu fotoğraf) de olabilir. Seçilmediyse sorun yok.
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
