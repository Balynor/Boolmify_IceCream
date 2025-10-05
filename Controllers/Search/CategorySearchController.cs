    using Boolmify.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/search/[controller]")]
    [AllowAnonymous]
    public class CategorySearchController:ControllerBase
    {
        private readonly ICategorySearchService _searchService;

        public CategorySearchController(ICategorySearchService searchService)
        {
            _searchService = searchService;
        }
        [HttpGet("{categoryId}/search")]
        public async Task<IActionResult> SearchInCategory(int categoryId, [FromQuery] string query, [FromQuery] int take = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Query cannot be empty");

            var products = await _searchService.SearchProductsInCategoryAsync(categoryId, query, take);
            if (!products.Any())
                return NotFound("No products found in this category");

            return Ok(products);
        }
    }