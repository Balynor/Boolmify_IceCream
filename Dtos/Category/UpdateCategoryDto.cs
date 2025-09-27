    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Dtos.Category;

    public class UpdateCategoryDto
    {
        [Required]
        [StringLength(100)]
        public string?  Name { get; set; } =  default!;
        [StringLength(500)]
        public string?  Description { get; set; }

        public string?  Slug { get; set; }
        [Required]
        public int?   ParentId { get; set; }
        
        
        public string? IconUrl { get; set; }
        
        public string? ImageUrl { get; set; }
        
    }