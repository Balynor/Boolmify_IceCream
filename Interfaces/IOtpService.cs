    using Boolmify.Dtos.RefreshToken;

    namespace Boolmify.Interfaces;

    public interface IOtpService
    {
        Task RequestAsync(RequestOtpDto dto);
        Task<AuthResultDto> VerifyAsync(VerifyOtpDto dto);

        string NormalizePhone(string phone); // Helper برای فرمت شماره  
    }