    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Dtos.RefreshToken;

    public class VerifyOtpDto
    {
        [Required, MaxLength(20)]
        public string Phone { get; set; } = default!;   // شماره موبایل

        [Required, MaxLength(6)]
        public string Code { get; set; } = default!;    // کد ۶ رقمی

        [MaxLength(20)]
        public string Purpose { get; set; } = "signup";

        [MaxLength(100)]
        public string? DeviceId { get; set; }
    }