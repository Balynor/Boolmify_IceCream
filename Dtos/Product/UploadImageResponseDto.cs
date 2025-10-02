    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Dtos.Product;

    public class UploadImageResponseDto
    {
        public string FileName { get; set; } = default!;
        public string Url { get; set; } = default!;
      
    }