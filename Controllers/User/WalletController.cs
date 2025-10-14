    using System.Security.Claims;
    using Boolmify.Dtos;
    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
    [ApiController]
    [Route("api/user/[controller]")]
    [Authorize(Roles = "User")]
    public class WalletController: ControllerBase
    {
        private readonly IWalletService _walletService;
       
        public WalletController(IWalletService walletService)
        {
            _walletService =  walletService;
        }
        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("my")]
        public async Task<ActionResult<WalletDto>> GetMyWallet()
        {
            var userId = GetUserId();
            var wallet = await _walletService.GetWalletAsync(userId);
            return Ok(wallet);
        }

        [HttpPost("deposit")]
        public async Task<ActionResult<WalletTransactionDto>> Deposit([FromBody] decimal amount )
        {
            if(amount <= 0) return BadRequest(new { message= "Invalid amount"});
            var userId = GetUserId();
            
            var result = await _walletService.DepositWalletAsync(userId, amount , "User deposit");
            return Ok(result);
            
        }

        [HttpPost("withdraw")]
        public async Task<ActionResult<WalletTransactionDto>> Withdraw([FromBody] decimal amount)
        {
            if(amount <= 0) return BadRequest(new { message = "Invalid amount"});
            var userId = GetUserId();
            try
            {
                var result = await _walletService.WithdrawWalletAsync(userId, amount, "User whithdraw");
                return Ok(result);
            }
            catch (Exception e)
            {
              return BadRequest(new {message = e.Message});
            }
           
        }
    }