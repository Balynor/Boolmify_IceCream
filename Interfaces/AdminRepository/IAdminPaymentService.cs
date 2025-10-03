    using Boolmify.Dtos.Payment;

    namespace Boolmify.Interfaces.ADminRepository;

    public interface IAdminPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
        Task<PaymentDto?> GetByIdPaymentAsync(int paymentId);
        Task<PaymentDto> UpdatePaymentstatusAsync(UpdatePaymentStatusDto dto);
    }