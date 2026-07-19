using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace MedicalSupplies.Mvc.Services
{
    public interface IFileUploadService
    {
        Task<string> SaveProductImageAsync(IFormFile file);
        void DeleteImage(string relativePath);
    }
}
