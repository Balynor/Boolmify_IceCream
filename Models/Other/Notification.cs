    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Models;

    public class Notification
    {
        public int  NotificationId { get; set; }
        
        [Required]
        public int  UserId { get; set; }

        public virtual AppUser User { get; set; } = default!;
        [Required , MaxLength(150)]
        public string  Title { get; set; } = default!;
        [Required ,  MaxLength(1000)]
        public string  Message { get; set; } = default!;

        public NotificationType  Type { get; set; }

        public int?  OrderId { get; set; }
         public Order?  Order { get; set; }
        public bool IsRead { get; set; } = false;

        public DateTime  CreatedAt { get; set; } =  DateTime.Now;
        

    }
    
   public enum NotificationType
    {
        GeneralMessage,
        PaymentSucceeded,
        PaymentFailed,
        OrderShipped,
        OrderDelivered,
        OrderCancelled,
        OrderCreated,
        OrderStatusChanged,
        TicketStatusChanged,
        ReviewStatusChanged
    }