    using Boolmify.Dtos.Coupon;

    namespace Boolmify.Interfaces.USerService;

    public interface ICouponService
    {
        Task<CouponDto> ApplyCouponAsync (string code);
    }