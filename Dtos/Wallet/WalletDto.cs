    using Boolmify.Models.Wallet;

    namespace Boolmify.Dtos;

    public class WalletDto
    {
        public int  WalletId { get; set; }
        public decimal Balance { get; set; }
        public List<WalletTransactionDto> Transactions { get; set; } = new();
    }