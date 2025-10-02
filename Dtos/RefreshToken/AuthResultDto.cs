    namespace Boolmify.Dtos.RefreshToken;

    public class AuthResultDto
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }

        public int UserId { get; set; }
        public string Phone { get; set; } = default!;
    }