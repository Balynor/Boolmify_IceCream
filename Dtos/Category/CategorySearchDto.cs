    namespace Boolmify.Dtos.Category;

    public class CategorySearchDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = default!;
        public string? IconUrl { get; set; }
        public string? ImageUrl { get; set; }
                
    }