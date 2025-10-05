    using System.Security.Claims;
    using Boolmify.Dtos.Payment;
    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
    [ApiController]
    [Route("api/user/[controller]")]
    [Authorize(Roles = "User")]
    public class PaymentControoler:ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentControoler(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }
        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("pay")]
        public async Task<ActionResult<PaymentDto>> CreatePaymentAsync([FromBody] CreatePaymentDto dto)
        {
            var  userId = GetUserId();
            var payment = await _paymentService.CreatePaymentAsync(dto, userId);
            if (payment == null) return BadRequest("order not found or not yours");
            return Ok(payment);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetMyPayment()
        {
            var userId = GetUserId();
            var payments = await _paymentService.GetAllPaymentsByUserIdAsync(userId);
            return Ok(payments);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetPaymentByIdAsync(int id)
        {
            var userId = GetUserId();
            var payment = await _paymentService.GetPaymentByIdAsync(id, userId);
            if (payment == null) return NotFound("Payment not found");
            return Ok(payment);
        }

        [HttpGet("verify/{orderId}")]
        [AllowAnonymous]
        public async Task<ActionResult<PaymentDto>> VerifyPaymentAsync(int orderId
            , [FromQuery] bool success, [FromQuery] string transactionId, [FromQuery] string? message = null)
        {
            var payment = await _paymentService.VerifyPaymentAsync(orderId,  transactionId, success, message);
            if (payment == null) return NotFound("Payment not found");
            return Ok(payment);
            
        }
        
           
        
        
    }