    namespace Boolmify.Interfaces;

    public interface IUploadService
    {
        Task<string> UploadImageAsync(IFormFile file);
    }