    using Boolmify.Dtos;
    using Boolmify.Models.Wallet;

    namespace Boolmify.Interfaces.USerService;

    public interface IWalletService
    {
        Task<WalletDto> GetWalletAsync(int userId);
        
        Task<WalletTransactionDto> DepositWalletAsync(int userId, decimal amount , string? description = null);
        
        Task<WalletTransactionDto> WithdrawWalletAsync(int userId, decimal amount, string? description = null);
        
    }