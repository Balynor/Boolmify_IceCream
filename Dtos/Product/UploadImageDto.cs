using System.ComponentModel.DataAnnotations;

namespace Boolmify.Dtos.Product;

public class UploadImageDto
{
    [Required]
    public IFormFile File { get; set; } = default!;
}