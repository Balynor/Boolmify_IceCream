    using System.ComponentModel.DataAnnotations;

    namespace Boolmify.Dtos.RefreshToken;

    public class RequestOtpDto
    {
        [Required, MaxLength(20)]
        public string Phone { get; set; } = default!;  
        
    }