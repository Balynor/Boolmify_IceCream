    using AutoMapper;
    using Boolmify.Data;
    using Boolmify.Dtos.Coupon;
    using Boolmify.Interfaces.USerService;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class CouponRepository:ICouponService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public CouponRepository(ApplicationDBContext context ,  IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<CouponDto?> ApplyCouponAsync(string code)
        { 
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("کد تخفیف ارسال نشده است.");

            var now = DateTime.Now;

            var coupon = await _context.Coupons.FirstOrDefaultAsync(c =>
                c.Code != null &&
                c.Code.ToLower() == code.ToLower() &&
                c.IsActive &&
                c.ValidFrom <= now &&
                (c.ValidTo == null || c.ValidTo >= now));

            if (coupon == null)
                return null;

            return _mapper.Map<CouponDto>(coupon);
        }
    }