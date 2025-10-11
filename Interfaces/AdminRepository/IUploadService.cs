    using Boolmify.Dtos.Product;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Interfaces;

    public interface IUploadService
    {
        Task<string> UploadImageAsync(IFormFile file);
    }