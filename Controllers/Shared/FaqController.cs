    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
    [ApiController]
    [Route("api/shared/[controller]")]
    [AllowAnonymous]
    public class FaqController: ControllerBase
    {
        private readonly IFaqService _faqService;

        public FaqController(IFaqService faqService)
        {
            _faqService = faqService;
        }
        [HttpGet]
        public async Task<IActionResult> GetActiveFAQs()
        {
            var faqs = await _faqService.GetActiveFAQsAsync();
            return Ok(faqs);
        }
    }