        using System.ComponentModel.DataAnnotations;

        namespace Boolmify.Models;

        public class Payment
        {
            public int  PaymentId { get; set; }
            [Required]
            public int  OrderId { get; set; }
            public Order  Order { get; set; } = default!;
            [Range(0,Double.MaxValue)]
            public decimal Amount { get; set; }
            public PaymentStatus  Status { get; set; } =  PaymentStatus.Pending;
            public DateTime  CreateAt { get; set; }=  DateTime.Now;
            public DateTime?  PaidAt { get; set; } =DateTime.Now;
            [MaxLength(200)]
            public string? TransactionId { get; set; }
            
            public string? GatewayMessage { get; set; }
        }
        public enum PaymentStatus
        {
         Pending,
         Completed,
         Failed,
         Refunded,
        }
       