    using Boolmify.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "Admin")]
    public class UploadController: ControllerBase
    {
        private readonly IUploadService _service;

        public UploadController(IUploadService service)
        {
         _service = service;   
        }
        [HttpPost("UploadImage")]
        public async Task<IActionResult> UploadImage([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("File is empty");
            var imageUrl = await _service.UploadImageAsync(file);
            return Ok(new { url = imageUrl });
        }
    }