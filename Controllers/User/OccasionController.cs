    using Boolmify.Dtos.Category;
    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
    [ApiController]
    [Route("Api/[controller]")]
    public class OccasionController:ControllerBase
    {
        private readonly IOccasionService _occasionService;

        public OccasionController(IOccasionService occasionService)
        {
            _occasionService = occasionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategoriesAsync()
        {
            var resualt = await _occasionService.GetOccasionsAsync();
            return Ok(resualt);
            
        }
        
    }