    using System.Collections;
    using Boolmify.Dtos.FAQ;
    using Boolmify.Interfaces.ADminRepository;
    using Boolmify.Models;
    using Boolmify.Repository.AdminRepository;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminFAQController: ControllerBase
    {
        private readonly IAdminFAQService  _FAQService;

        public AdminFAQController(IAdminFAQService FAQService)
        {
            _FAQService = FAQService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FAQDto>>> GetAllFAQsAsync([FromQuery] string? search , [FromQuery] int pageNumbe = 1, [FromQuery] int pageSize = 10 )
        {
            var  result = await _FAQService.GetAllAsync(search, pageNumbe, pageSize);
            
            return Ok(result);
        }

        [HttpGet("{id}" , Name = "GetFaqById")]
        public async Task<ActionResult<FAQDto>> GetByIdAsync(int id)
        {
            var faq = await _FAQService.GetByIdAsync(id);
            if (faq == null) return NotFound();
            return Ok(faq);
        }

        [HttpPost]
        public async Task<ActionResult<FAQDto>> CreateFAQAsync( CreateFAQDto dto)
        {
            var faq = await _FAQService.CreateAsync(dto);
            return CreatedAtRoute("GetById",new { id = faq.FaqId }, faq);
            
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<FAQDto>> UpdateFAQAsync(int id , UpdateFAQDto dto)
        {
          if (!ModelState.IsValid) return BadRequest(ModelState);
          if(id != dto.FaqId) return BadRequest("ID mismatch");
          var updated = await _FAQService.UpdateAsync(dto);
          return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteFAQAsync(int id)
        {
            var faq = await _FAQService.DeleteAsync(id);
            if (faq == null) return NotFound("FAQ not found");
            return Ok(faq);
        }

        [HttpPatch("{id}/toggle")]
        public async Task<ActionResult> ToggleActiveAsync(int id)
        {
            var faq = await _FAQService.ToogleActiveAsync(id);
            if (faq == null) return NotFound("FAQ not found");
            return Ok(new { message = "FAQ status toggled", newStatus = faq.IsActive });
        }
        
        
    }