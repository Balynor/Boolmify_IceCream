    using System.Security.Cryptography;
    using System.Text;
    using Boolmify.Data;
    using Boolmify.Dtos.RefreshToken;
    using Boolmify.Interfaces;
    using Boolmify.Models;
    using Boolmify.Models.OTP;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Services;

    public class OtpService: IOtpService
    {
        private readonly ApplicationDBContext  _context;
        private readonly ISmsSender _sms;
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly string _pepper;

        public OtpService(ApplicationDBContext context, UserManager<AppUser> userManager
            , ISmsSender sms,  ITokenService tokenService , IConfiguration config)
        {
            _context = context;
            _sms = sms;
            _userManager = userManager;
            _tokenService = tokenService;
            _pepper = config["Security:Otp:Pepper"] ?? "ChangeThisPepperInProduction";

        }
        private const int OtpLength = 6;
        private readonly TimeSpan OtpTtl = TimeSpan.FromMinutes(2);
        private const int MaxAttempts = 5;
        private readonly TimeSpan CooldownBetweenRequest = TimeSpan.FromSeconds(60);
        
        
        public async Task RequestAsync(RequestOtpDto dto)
        {
           var phone = NormalizePhone(dto.Phone);
           // rate limit: حداقل ۶۰ ثانیه فاصله بین درخواست‌ها
           var last = await _context.OtpTokens.Where(x => x.Phone == phone && !x.IsUsed)
               .OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
           
           if (last != null && DateTime.Now - last.CreatedAt < CooldownBetweenRequest) 
               throw new InvalidOperationException("Try Again later");
           var code = GenerateNumericCode(OtpLength);
           var codeHAsh = HashOtp(code, phone);

           var token = new OtpToken
           {
               Phone = phone,
               CodeHash = codeHAsh,
               ExpiresAt = DateTime.Now.Add(OtpTtl),
               Purpose = dto.Purpose,
               DeviceId = dto.DeviceId
           };
            _context.OtpTokens.Add(token);
            await _context.SaveChangesAsync();
            // ارسال SMS
            var msg = $"کد ورود شما: {code}\nاعتبار تا {OtpTtl.TotalMinutes:#} دقیقه.";
            await _sms.SendAsync(phone, msg);
        }

        public async Task<AuthResultDto> VerifyAsync(VerifyOtpDto dto)
        {
            var phone = NormalizePhone(dto.Phone);
            var now = DateTime.Now;

            var token = await _context.OtpTokens
                .Where(x => x.Phone == phone && !x.IsUsed && x.Purpose == dto.Purpose)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (token == null)
                throw new InvalidOperationException("کدی یافت نشد. دوباره درخواست دهید.");

            if (token.ExpiresAt < now)
                throw new InvalidOperationException("کد منقضی شده است.");

            if (token.AttemptCount >= MaxAttempts)
                throw new InvalidOperationException("تعداد تلاش بیش از حد مجاز است.");

            var incomingHash = HashOtp(dto.Code, phone);
            if (!SlowEquals(incomingHash, token.CodeHash))
            {
                token.AttemptCount++;
                await _context.SaveChangesAsync();
                throw new InvalidOperationException("کد اشتباه است.");
            }

            token.IsUsed = true;
            await _context.SaveChangesAsync();

            // پیدا/ایجاد کاربر
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phone);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = $"u_{phone}",
                    PhoneNumber = phone,
                    PhoneNumberConfirmed = true,
                    Identifier = Guid.NewGuid().ToString("N")
                };
                var createRes = await _userManager.CreateAsync(user);
                if (!createRes.Succeeded)
                {
                    var errs = string.Join(" | ", createRes.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"ایجاد کاربر ناموفق بود: {errs}");
                }
            }

            var (accessToken, refreshToken) = await _tokenService.CreateToken(user);

            return new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                UserId = user.Id,
                Phone = phone
            };
        }
        

        public string NormalizePhone(string phone)
        {
            var p = new string(phone.Where(char.IsDigit).ToArray());
            if (p.StartsWith("0")) p = "98" + p.Substring(1);
            if (p.StartsWith("9") && p.Length == 10) p = "98" + p;
            return p;
        }
        
        
        // ---------- Helpers ----------
        

        private static string GenerateNumericCode(int len)
        {
            var rng = RandomNumberGenerator.Create();
            var bytes = new byte[len];
            rng.GetBytes(bytes);
            return string.Concat(bytes.Select(b => (b % 10).ToString()));
        }

        private string HashOtp(string code, string phone)
        {
            using var h = new HMACSHA256(Encoding.UTF8.GetBytes(_pepper));
            var data = Encoding.UTF8.GetBytes($"{code}|{phone}");
            return Convert.ToHexString(h.ComputeHash(data));
        }

        private static bool SlowEquals(string a, string b)
        {
            var ba = Convert.FromHexString(a);
            var bb = Convert.FromHexString(b);
            uint diff = (uint)ba.Length ^ (uint)bb.Length;
            for (int i = 0; i < ba.Length && i < bb.Length; i++)
                diff |= (uint)(ba[i] ^ bb[i]);
            return diff == 0;
        }
    }