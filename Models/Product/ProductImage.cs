    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Models;

    public class ProductImage
    {
        
        public int ProductImageId { get; set; }

        [Required]
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = default!;

        [Required, MaxLength(500)]
        public string ImageUrl { get; set; } = default!;

        // برای نمایش به‌صورت کاور
        public bool IsPrimary { get; set; } = false;

        // ترتیب نمایش
        public int SortOrder { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }