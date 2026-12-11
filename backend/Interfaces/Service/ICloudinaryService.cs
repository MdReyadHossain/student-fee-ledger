using CloudinaryDotNet.Actions;
using backend_asp_template.Helpers.Utils;

namespace backend_asp_template.Interfaces.Service
{
    public interface ICloudinaryService
    {
        Task<ServiceReturn<object>> UploadImageAsync(IFormFile file);
        Task<ServiceReturn<object>> UploadFileAsync(IFormFile file);
        Task<ServiceReturn<object>> ListFilesOfFolderAsync(string folder);
        Task<ServiceReturn<object>> DeleteFileAsync(string publicId);
    }
}
