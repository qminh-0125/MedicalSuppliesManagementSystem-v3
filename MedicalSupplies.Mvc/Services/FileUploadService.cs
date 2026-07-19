using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalSupplies.Mvc.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileUploadService> _logger;

        public FileUploadService(IWebHostEnvironment environment, ILogger<FileUploadService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string> SaveProductImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File tai len khong hop le.");
            }

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowed.Contains(ext))
            {
                throw new InvalidOperationException("Dinh dang file khong duoc phep. Chi cho phep .jpg, .jpeg, .png, .webp.");
            }

            if (file.Length > 2 * 1024 * 1024)
            {
                throw new InvalidOperationException("Dung luong file vuot qua gioi han 2MB.");
            }

            var safeName = $"{Guid.NewGuid():N}{ext}";
            var folder = Path.Combine(_environment.WebRootPath, "uploads", "products");
            
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var filePath = Path.Combine(folder, safeName);

            var fullFolderPath = Path.GetFullPath(folder);
            var fullFilePath = Path.GetFullPath(filePath);
            if (!fullFilePath.StartsWith(fullFolderPath, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Phat hien hanh vi truy cap duong dan trai phep (Path Traversal).");
            }

            using (var stream = new FileStream(filePath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation("Luu anh san pham thanh cong: {SafeName}", safeName);
            return $"/uploads/products/{safeName}";
        }

        public void DeleteImage(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            var normalizedPath = relativePath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_environment.WebRootPath, normalizedPath);

            var webRootFullPath = Path.GetFullPath(_environment.WebRootPath);
            var fileFullPath = Path.GetFullPath(fullPath);

            if (!fileFullPath.StartsWith(webRootFullPath, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Tu choi xoa file ngoai thu muc webroot: {FullPath}", fileFullPath);
                return;
            }

            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("Xoa anh cu thanh cong: {FullPath}", fullPath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Loi khi xoa anh cu: {FullPath}", fullPath);
                }
            }
        }
    }
}
