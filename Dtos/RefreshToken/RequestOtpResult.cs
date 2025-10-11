    namespace Boolmify.Dtos.RefreshToken;

    public class RequestOtpResult
    {
        // آیا SMS جدید ارسال شده؟
        public bool Sent { get; set; }

        // در صورت عدم ارسال، ثانیه‌های باقی‌مانده اعتبار کد قبلی
        public int RemainingSeconds { get; set; }

        // پیام دلخواه جهت نمایش به کاربر (فارسی)
        public string Message { get; set; } = string.Empty;
    }