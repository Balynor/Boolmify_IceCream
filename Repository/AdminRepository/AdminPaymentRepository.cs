    using AutoMapper;
    using Boolmify.Data;
    using Boolmify.Dtos.Payment;
    using Boolmify.Interfaces.ADminRepository;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminPaymentRepository:IAdminPaymentService
    {
        private readonly ApplicationDBContext  _Context;
        private readonly IMapper _mapper;

        public AdminPaymentRepository(ApplicationDBContext context, IMapper mapper)
        {
            _Context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            var payments =await _Context.Payments.Include(p=>p.Order)
                .ToListAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<PaymentDto?> GetByIdPaymentAsync(int paymentId)
        {
            var payment = await _Context.Payments.Include(p=>p.Order)
                .FirstOrDefaultAsync(p=>p.PaymentId == paymentId);
            return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto> UpdatePaymentstatusAsync(UpdatePaymentStatusDto dto)
        {
            var payment = await _Context.Payments.FirstOrDefaultAsync(p=>p.OrderId == dto.PaymentId);
            if (payment == null) return null;
            if (Enum.TryParse<PaymentStatus>(dto.Status, true, out var newStatus))
            {
                payment.Status = newStatus;
                if (newStatus == PaymentStatus.Completed)
                    payment.PaidAt = DateTime.Now;
                await _Context.SaveChangesAsync();
                return _mapper.Map<PaymentDto>(payment);
            }

            return null;
        }
        
    }