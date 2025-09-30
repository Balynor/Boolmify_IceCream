    namespace Boolmify.Dtos.Product;

    public class ProductSearchDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public List<string> ImageUrls { get; set; } = new();
    }