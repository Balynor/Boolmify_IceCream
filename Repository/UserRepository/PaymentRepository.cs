    using AutoMapper;
    using Boolmify.Data;
    using Boolmify.Dtos.Payment;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class PaymentRepository:IPaymentService
    {
        private readonly ApplicationDBContext  _Context;
        private readonly IMapper _mapper;

        public PaymentRepository(ApplicationDBContext context, IMapper mapper)
        {
            _Context = context;
            _mapper = mapper;
        }
        public async Task<PaymentDto?> CreatePaymentAsync(CreatePaymentDto dto, int userId)
        {
           var order = await _Context.Orders.FirstOrDefaultAsync(o=>o.OrderId == dto.OrderId && o.UserId == userId);
           if (order == null) return null;
           var payment = new Payment
           {
               OrderId = dto.OrderId,
               Amount = dto.Amount,
               Status = PaymentStatus.Pending,
               CreateAt = DateTime.Now
           };
            _Context.Payments.Add(payment);
           await _Context.SaveChangesAsync();
           return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsByUserIdAsync(int userId)
        {
            var payment = await _Context.Payments.Include(o => o.Order)
                .Where(p => p.Order.UserId == userId).ToListAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(payment);
        }

        public async Task<PaymentDto?> GetPaymentByIdAsync(int paymentId, int userId)
        {
           var payment = await _Context.Payments.Include(o => o.Order)
               .FirstOrDefaultAsync(o => o.PaymentId == paymentId && o.Order.UserId == userId);
           return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto?> VerifyPaymentAsync(int orderId, string transactionId, bool isSuccess, string? message = null)
        {
           var payment = await _Context.Payments.FirstOrDefaultAsync(o => o.OrderId == orderId);
           if (payment == null) return null;
           if (isSuccess)
           {
               payment.Status = PaymentStatus.Completed;
               payment.TransactionId = transactionId;
               payment.PaidAt = DateTime.Now;
               payment.GatewayMessage = message ?? "Payment successful";
           }
           else
           {
               payment.Status = PaymentStatus.Failed;
               payment.TransactionId = transactionId;
               payment.GatewayMessage = message ?? "Payment failed";
           }
           await _Context.SaveChangesAsync();
           return _mapper.Map<PaymentDto>(payment);
        }
    }