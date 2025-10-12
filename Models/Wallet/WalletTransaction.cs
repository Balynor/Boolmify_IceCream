    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Models.Wallet;

    public class WalletTransaction
    {
        [Key]
        public int  TransactionId { get; set; }
        
        [Required]
        public int  WalletId { get; set; }
        public Wallet  wallet { get; set; } =default!;
        public decimal  Amount { get; set; }
        public WalletTransactionType Type { get; set; }
        
        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime  CreatedAt { get; set; } = DateTime.Now;
        
    }
    
    public enum WalletTransactionType
    {
        Deposit,    // شارژ
        Withdraw,   // برداشت
        Refund,     // بازگشت وجه
        Payment     // پرداخت سفارش
    }