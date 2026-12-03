using Project1.Exceptions;
using Project1.Services.Interfaces;

namespace Project1.Services.Implementations
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;

        // أقصى حجم مسموح: 2 ميجابايت
        private const long MaxFileSizeInBytes = 2 * 1024 * 1024;

        private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        private readonly string[] _allowedMimeTypes = ["image/jpeg", "image/png", "image/webp"];

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string subFolder)
        {
            // 1. التأكد إن الملف مش فاضي
            if (file is null || file.Length == 0)
                throw new BadRequestException("Please select a valid non-empty file.");

            // 2. التحقق من الحجم (Size Validation)
            if (file.Length > MaxFileSizeInBytes)
                throw new BadRequestException("File size exceeds the maximum allowed limit of 2 MB.");

            // 3. التحقق من الامتداد والـ MIME Type (Type Validation)
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !_allowedExtensions.Contains(extension))
                throw new BadRequestException("Invalid file extension. Allowed types: .jpg, .jpeg, .png, .webp.");

            if (!_allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
                throw new BadRequestException("Invalid file content type.");

            // 4. تجهيز مسار الحفظ داخل wwwroot
            var webRootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var targetFolder = Path.Combine(webRootPath, "images", subFolder);

            if (!Directory.Exists(targetFolder))
                Directory.CreateDirectory(targetFolder);

            // 5. توليد اسم فريد وحفظ الملف
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var fullFilePath = Path.Combine(targetFolder, uniqueFileName);

            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // نرجع المسار النسبي اللي هيتخزن في الداتابيز
            return $"/images/{subFolder}/{uniqueFileName}";
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            var webRootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var cleanRelativePath = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(webRootPath, cleanRelativePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}