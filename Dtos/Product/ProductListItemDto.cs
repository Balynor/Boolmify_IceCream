    namespace Boolmify.Dtos.Product;
    //Landing
    public class ProductListItemDto
    {
        public int  ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public decimal? DiscountPrice { get; set; } = default!;
        public decimal Price { get; set; }
        
        public string  Arrangement { get; set; }=default!;
        public long  ViewsCount { get; set; }
        public long  SalesCount { get; set; }

        public string?  ImageUrl { get; set; } // اولین عکس برای نمایش لیست
    }