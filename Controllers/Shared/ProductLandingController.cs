    using Boolmify.Dtos.Product;
    using Boolmify.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/shared/[controller]")]
    [AllowAnonymous]
    public class ProductLandingController: ControllerBase
    {
        private readonly IProductLandingService _landingService;

        public ProductLandingController(IProductLandingService landingService)
        {
            _landingService = landingService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductListItemDto>), 200)]
        public async Task<IActionResult> GetLandingProducts([FromQuery] ProductListQuery query)
        {
            if (query.PageNumber <= 0) query.PageNumber = 1;
            if (query.PageSize <= 0 || query.PageSize > 100) query.PageSize = 10;

            if (query.MinPrice.HasValue &&  query.MaxPrice.HasValue && query.MinPrice.Value > query.MaxPrice.Value)
            {
                return BadRequest(new {error = "Price must be greater than or equal to MinPrice.Value"});
            }
            
            var resualt = await _landingService.GetLandingCatalogAsync(query);
            
            return Ok(resualt);
            
        }
    }