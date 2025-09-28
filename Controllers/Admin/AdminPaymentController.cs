    using Boolmify.Dtos.Payment;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminPaymentController: ControllerBase
    {
        private readonly IAdminPaymentService _paymentService;

        public AdminPaymentController(IAdminPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAllPaymentsAsync()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok (payments);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetPaymentByIdAsync(int id)
        {
            var payment = await _paymentService.GetByIdPaymentAsync(id);
            if (payment == null) return NotFound("Payment not found");
            return Ok(payment);
        }



        [HttpPut("Status")]
        public async Task<ActionResult<PaymentDto>> UpdatePaymentStatusAsync([FromBody] UpdatePaymentStatusDto dto)
        {
            var updated = await _paymentService.UpdatePaymentstatusAsync(dto);
            if (updated == null) return NotFound("Payment not found or invalid Status");
            return Ok(updated);
        }
        
    }