    namespace Boolmify.Models;

    public class Favorite
    {
        public int  FavoriteId { get; set; }

        public int  UserId { get; set; }
        public virtual AppUser User { get; set; } = default!;
        
        public int  ProductId { get; set; }
        public virtual Product Product { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }