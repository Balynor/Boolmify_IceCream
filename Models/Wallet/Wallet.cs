    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Models.Wallet;

    public class Wallet
    {
        [Key]
        public int  WalletId { get; set; }
        
        [Required]
        public int  UserId { get; set; }
        public AppUser User { get; set; } = default!;

        [Range(0, Double.MaxValue)]
        public decimal Balance { get; set; } = 0;

        public DateTime  CraetedAt { get; set; } =  DateTime.Now;
        public List<WalletTransaction> Transactions { get; set; } = new();

    }