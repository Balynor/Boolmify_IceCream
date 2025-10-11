    using Boolmify.Dtos.RefreshToken;
    using Boolmify.Interfaces;
    using Boolmify.Models;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/auth/[controller]")]
    public class AuthOtpController: ControllerBase
    {
        private readonly IOtpService _otpService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;

        public AuthOtpController(IOtpService otpService, UserManager<AppUser> userManager, ITokenService tokenService)
        {
            _otpService = otpService;
            _userManager = userManager;
            _tokenService = tokenService;
        }
        
        [HttpPost("request")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(429)]
        public async Task<IActionResult> Request([FromBody] RequestOtpDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var result = await _otpService.RequestAsync(dto);
            if (!result.Sent) return Ok(new { message = result.Message, remainingSeconds = result.RemainingSeconds });
            return Ok(new { message = result.Message });
        }

        // تایید کد OTP و صدور توکن‌ها (ثبت‌نام خودکار در صورت نبود کاربر)
        [HttpPost("verify")]
        [ProducesResponseType(typeof(AuthResultDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Verify([FromBody] VerifyOtpDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                // VerifyAsync خودش: کد را اعتبارسنجی می‌کند، کاربر را پیدا/ایجاد می‌کند و توکن برمی‌گرداند
                var result = await _otpService.VerifyAsync(dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("منقضی") || ex.Message.Contains("اشتباه"))
                    return Unauthorized(new { error = ex.Message });

                return BadRequest(new { error = ex.Message });
            }
        }
    }