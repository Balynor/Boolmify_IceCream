    using Boolmify.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/search/[controller]")]
    [AllowAnonymous]
    public class OccasionSearchController:ControllerBase
    {
        private readonly IOccasionSearchService _searchService;

        public OccasionSearchController(IOccasionSearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpGet("{occasionId}/search")]
        public async Task<IActionResult> SearchInOccasion(int occasionId, [FromQuery] string query,
            [FromQuery] int take = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Query cannot be empty");

            var products = await _searchService.SearchProductsInOccasionAsync(occasionId, query, take);

            if (!products.Any())
                return NotFound("No products found in this occasion");

            return Ok(products);
        }
    }