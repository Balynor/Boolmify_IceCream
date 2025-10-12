    namespace Boolmify.Dtos;

    public class WalletTransactionDto
    {
        public int TransactionId { get; set; }
        public decimal  Amount { get; set; }
        public string Type { get; set; } = default!;
        public string?  Description { get; set; }
        
        public DateTime  CreatedAt { get; set; }
        
        
    }