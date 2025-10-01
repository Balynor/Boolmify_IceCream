    using AutoMapper;
    using Boolmify.Data;
    using Boolmify.Dtos.Payment;
    using Boolmify.Interfaces;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class PaymentRepository:IPaymentService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        private readonly INotificationService _notifService;
        

        public PaymentRepository(ApplicationDBContext context, IMapper mapper , INotificationService notifService)
        {
            _context = context;
            _mapper = mapper;
            _notifService = notifService;
        }
        public async Task<PaymentDto?> CreatePaymentAsync(CreatePaymentDto dto, int userId)
        {
           var order = await _context.Orders.FirstOrDefaultAsync(o=>o.OrderId == dto.OrderId && o.UserId == userId);
           if (order == null) return null;
           var payment = new Payment
           {
               OrderId = dto.OrderId,
               Amount = dto.Amount,
               Status = PaymentStatus.Pending,
               CreateAt = DateTime.Now
           };
            _context.Payments.Add(payment);
           await _context.SaveChangesAsync();
           
           await _notifService.CreateAsync(
               userId: order.UserId,
               title: "پرداخت موفق",
               message: $"پرداخت سفارش #{order.OrderId} با موفقیت انجام شد.",
               type: NotificationType.PaymentSucceeded,
               orderId: order.OrderId
           );

           return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsByUserIdAsync(int userId)
        {
            var payment = await _context.Payments.Include(o => o.Order)
                .Where(p => p.Order.UserId == userId).ToListAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(payment);
        }

        public async Task<PaymentDto?> GetPaymentByIdAsync(int paymentId, int userId)
        {
           var payment = await _context.Payments.Include(o => o.Order)
               .FirstOrDefaultAsync(o => o.PaymentId == paymentId && o.Order.UserId == userId);
           return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto?> VerifyPaymentAsync(int orderId, string transactionId, bool isSuccess, string? message = null)
        {
           var payment = await _context.Payments.FirstOrDefaultAsync(o => o.OrderId == orderId);
           if (payment == null) return null;
           if (isSuccess)
           {
               payment.Status = PaymentStatus.Completed;
               payment.TransactionId = transactionId;
               payment.PaidAt = DateTime.Now;
               payment.GatewayMessage = message ?? "Payment successful";
               await _notifService.CreateAsync(
                   userId: payment.Order.UserId,
                   title: "پرداخت موفق",
                   message: $"پرداخت سفارش #{payment.OrderId} با موفقیت انجام شد.",
                   type: NotificationType.PaymentSucceeded,
                   orderId: payment.OrderId
               );
           }
           else
           {
               payment.Status = PaymentStatus.Failed;
               payment.TransactionId = transactionId;
               payment.GatewayMessage = message ?? "Payment failed";
               await _notifService.CreateAsync(
                   userId: payment.Order.UserId,
                   title: "پرداخت ناموفق",
                   message: $"پرداخت سفارش #{payment.OrderId} کامل نشد. لطفاً مجدداً تلاش کنید.",
                   type: NotificationType.PaymentFailed,
                   orderId: payment.OrderId
               );
           }
           await _context.SaveChangesAsync();
           return _mapper.Map<PaymentDto>(payment);
        }
    }