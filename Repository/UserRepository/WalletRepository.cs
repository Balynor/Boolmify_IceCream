    using AutoMapper;
    using Boolmify.Data;
    using Boolmify.Dtos;
    using Boolmify.Interfaces;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Boolmify.Models.Wallet;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class WalletRepository:IWalletService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        private readonly INotificationService  _notifService;

        public WalletRepository(ApplicationDBContext context ,  IMapper mapper, INotificationService notifService)
        {
            _context = context;
            _mapper = mapper;
            _notifService = notifService;
        }
        public async Task<WalletDto> GetWalletAsync(int userId)
        {
            var wallet = await _context.Wallets.Include(w=>w.Transactions)
                .FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null)
            {
                 wallet = new Wallet{UserId = userId , Balance = 0};
                _context.Wallets.Add(wallet);
                await _context.SaveChangesAsync();
            }
            
            return _mapper.Map<WalletDto>(wallet);
        }

        public async Task<WalletTransactionDto> DepositWalletAsync(int userId, decimal amount, string? description = null)
        {
            var wallet = await _context.Wallets.Include(w => w.Transactions)
                .FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null)
            {
                wallet = new Wallet{UserId = userId, Balance = 0};
                _context.Wallets.Add(wallet);
            }
            wallet.Balance += amount;
            var transaction = new WalletTransaction
            {
                wallet = wallet,
                Amount = amount,
                Type = WalletTransactionType.Deposit,
                Description = description ?? "wallet deposit"

            };
            wallet.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            await _notifService.CreateAsync(userId,
                "Wallet charge shod",
                $"Mablagh {amount:n0} be wallet shoma ezafe shod.",
                NotificationType.GeneralMessage);
            
            return _mapper.Map<WalletTransactionDto>(transaction);
        }

        public async Task<WalletTransactionDto> WithdrawWalletAsync(int userId, decimal amount, string? description = null)
        {
            var wallet = await _context.Wallets.Include(w => w.Transactions)
                .FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null) throw new Exception("Wallet not found");
            if (amount <= 0)  throw new Exception("Amount must be greater than zero");
            if (wallet.Balance < amount)
            {
                await _notifService.CreateAsync(
                    userId,
                    "Bardasht namovafagh",
                    $"Mablagh darkhasti ({amount:n0}) bishtar az mojodi wallet shoma ast ({wallet.Balance:n0}).",
                    NotificationType.GeneralMessage
                );
                throw new Exception("Insufficient wallet balance");
            }
            wallet.Balance -= amount;
            var transaction = new WalletTransaction
            {
                wallet = wallet,
                Amount = -amount,
                Type = WalletTransactionType.Withdraw,
                Description = description ?? "wallet withdraw"
            };
            wallet.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            await _notifService.CreateAsync(userId,
                "Bardasht az wallet",
                $"Mablagh {amount:n0} az wallet shoma kam shod.",
                NotificationType.GeneralMessage);
            
            return _mapper.Map<WalletTransactionDto>(transaction);
        }
    }