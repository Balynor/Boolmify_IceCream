    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Models.OTP;

    public class OtpToken
    {
        public int  OtpTokenId { get; set; }

        [Required, MaxLength(20)] 
        public string Phone { get; set; } = default!;
        [Required, MaxLength(20)]
        public string CodeHash { get; set; } = default!;

        public DateTime ExpiresAt { get; set; }
        public DateTime  CreatedAt { get; set; }= DateTime.Now;

        public int AttemptCount { get; set; } = 0;
        public bool IsUsed { get; set; } = false;

        public string?  Purpose { get; set; }
        public string?  DeviceId { get; set; }
        

    }