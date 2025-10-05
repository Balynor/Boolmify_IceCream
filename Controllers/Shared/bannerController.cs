    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
    [ApiController]
    [Route("api/shared/[controller]")]
    [AllowAnonymous]
    public class bannerController: ControllerBase
    {
        private readonly IBannerService _bannerService;

        public bannerController(IBannerService bannerService)
        {
            _bannerService = bannerService;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetBannersAsync()
        {
            var banner = await _bannerService.GetAllBannersAsync();
            return Ok(banner);
            
        }
    }
    