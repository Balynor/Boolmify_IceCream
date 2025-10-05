    using Boolmify.Interfaces;

    namespace Boolmify.Repository;

    public class UploadRepository:IUploadService
    {
        private readonly IWebHostEnvironment _env;

        public UploadRepository(IWebHostEnvironment env)
        {
            _env = env;
        }
        public async Task<string> UploadImageAsync(IFormFile file)
        {
                if (file==null || file.Length == 0) throw new ArgumentException("File is null or empty");
                var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
                 var uploadPath = Path.Combine(webRoot, "Uploads", "Product");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
                var extension = Path.GetExtension(file.FileName);
                 var filename = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadPath, filename);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                var relativePath = $"/Uploads/Product/{filename}";
                return relativePath;
            
        }
    }