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
                var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads", "Product");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
                var filename = $"{Guid.NewGuid()}-{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadPath, filename);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                var relativePath = $"/Uploads/Product/{filename}";
                return relativePath;
            
        }
    }