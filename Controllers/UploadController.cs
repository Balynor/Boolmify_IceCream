    using Boolmify.Dtos.Product;
    using Boolmify.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UploadController : ControllerBase
    {
        private readonly IUploadService _service;

        public UploadController(IUploadService service)
        {
            _service = service;
        }

        [HttpPost("UploadImage")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<UploadImageResponseDto>> UploadImage([FromForm] UploadImageDto dto
            , [FromServices]  IUploadService uploadService)
        {
            var relativePath = await uploadService.UploadImageAsync(dto.File);

            var url = $"{Request.Scheme}://{Request.Host}{relativePath}";

            return Ok(new UploadImageResponseDto
            {
                FileName = Path.GetFileName(relativePath),
                Url = url
            });
        }
    }