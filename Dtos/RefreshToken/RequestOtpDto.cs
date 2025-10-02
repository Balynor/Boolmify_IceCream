    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Dtos.RefreshToken;

    public class RequestOtpDto
    {
        [Required, MaxLength(20)]
        public string Phone { get; set; } = default!;  

        [MaxLength(20)]
        public string Purpose { get; set; } = "signup"; // signup | login | reset (پیش‌فرض signup)

        [MaxLength(100)]
        public string? DeviceId { get; set; }   // اختیاری
    }