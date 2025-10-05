    using Boolmify.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/search/[controller]")]
    public class LandingController:ControllerBase
    {
        private readonly ILandingService _landingService;

        public LandingController(ILandingService landingService)
        {
            _landingService = landingService;
        }
        [AllowAnonymous]
        [HttpGet("GelobalSearch")]
        public async Task<IActionResult> GelobalSearch([FromQuery] string query , [FromQuery] int page)
        {
            if (string.IsNullOrWhiteSpace(query)) return BadRequest("Search query is required");
            var resualt = await _landingService.GlobalSearchAsync(query, page);
            return Ok(resualt);
        }
        
        [AllowAnonymous]
        [HttpGet("suggestions")]
        public async Task<IActionResult> GetSuggestions([FromQuery] string query, [FromQuery] int take = 5)
        {
            var suggestions = await _landingService.GetSuggestionsAsync(query, take);
            return Ok(suggestions);
        }
        
        [AllowAnonymous]
        [HttpGet("popup-suggestions")]
        public async Task<IActionResult> GetPopupSuggestions([FromQuery] int take = 5)
        {
            var suggestions = await _landingService.GetSuggestionsAsync(null, take); 
            return Ok(suggestions);
        }
    }