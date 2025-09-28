    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Dtos.Product;

    public class CreateProductImageDto
    {
        
        [Required]
        public int ProductId { get; set; }

        [Required, MaxLength(500)]
        public string ImageUrl { get; set; } = default!;

        public bool IsPrimary { get; set; } = false;
        public int SortOrder { get; set; } = 0;
    }