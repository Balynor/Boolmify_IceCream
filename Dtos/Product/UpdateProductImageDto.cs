    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Dtos.Product;

    public class UpdateProductImageDto
    {
        
        [Required]
        public int ProductImageId { get; set; }

        [MaxLength(500)] 
        public string? ImageUrl { get; set; }

        public bool IsPrimary { get; set; } = false;
        public int? SortOrder { get; set; }
      
        
    }