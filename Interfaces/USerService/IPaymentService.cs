    using Boolmify.Dtos.Payment;

    namespace Boolmify.Interfaces.USerService;

    public interface IPaymentService
    {
        Task<PaymentDto?> CreatePaymentAsync(CreatePaymentDto dto , int userId);
        
        Task<IEnumerable<PaymentDto>> GetAllPaymentsByUserIdAsync(int userId);
        //gereftan ye pardakht khas marbot be karbar
        Task<PaymentDto?> GetPaymentByIdAsync(int paymentId , int userId);
        
        Task<PaymentDto?> VerifyPaymentAsync(int orderId , string transactionId , bool isSuccess, string? message = null);
        
    }