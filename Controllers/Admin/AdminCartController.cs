    using Boolmify.Dtos.Cart;
    using Boolmify.Helper;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminCartController: ControllerBase
    {
        private readonly IAdminCartService  _cartService;

        public AdminCartController(IAdminCartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCartsAsync([FromQuery] bool? isActive , [FromQuery]  int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
               var carts = await _cartService.GetAllCartsAsync(pageNumber, pageSize , isActive);
               return Ok(carts);
        }

        [HttpGet("{cartId}")]
        public async Task<IActionResult> GetCartByIdAsync(int cartId)
        {
            var cart = await _cartService.GetCartByIdAsync(cartId);
            if (cart == null) return NotFound("Cart not found");
            return Ok(cart);
        }

        [HttpDelete("{cartId}")]
        public async Task<IActionResult> DeleteCartAsync(int cartId)
        {
            var cart = await _cartService.DeleteCartAsync(cartId);
            if (!cart) return BadRequest("Cart not found");
            return NoContent();
        }
    }