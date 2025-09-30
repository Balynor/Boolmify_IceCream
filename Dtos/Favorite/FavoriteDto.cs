    namespace Boolmify.Dtos.Favorite;

    public class FavoriteDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        
        public List<string> ImageUrls { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }