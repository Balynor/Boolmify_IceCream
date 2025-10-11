    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics.CodeAnalysis;
    using Boolmify.Helper;

    namespace Boolmify.Models;

    public class Review
    {
        public int  ReviewId { get; set; }
        public int  ProductId { get; set; }
        public virtual Product Product { get; set; } = default!;
        public int  UserId { get; set; }
        public virtual AppUser User { get; set; } = default!;
        [Range(1,5)]
        public int  Rating { get; set; }
        
        [StringLength(1000)]
        [DisallowUrl] 
        public string?  Comment { get; set; }

        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public DateTime  CreatedAt { get; set; } =  DateTime.Now;
        public DateTime?  UpdateAt { get; set; }
        
    }
    public enum ReviewStatus
    {
        Pending = 0,   // تازه ثبت شده و در انتظار تأیید
        Approved = 1,  // تأیید شده توسط ادمین
        Rejected = 2   // رد شده توسط ادمین
    }