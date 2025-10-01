    using Boolmify.Dtos.Product;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminProductImageController:ControllerBase
    {
        private readonly IAdminProductImageService _service;

        public AdminProductImageController(IAdminProductImageService service)
        {
            _service = service;
        }
        
        [HttpGet("product/{productId:int}")]
        public async Task<IActionResult> GetByProduct(int productId)
            => Ok(await _service.GetByProductAsync(productId));

        // GET /api/admin/ProductImage/10
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var img = await _service.GetByIdAsync(id);
            return img == null ? NotFound() : Ok(img);
        }

        // POST /api/admin/ProductImage
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductImageDto dto)
        {
            var img = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = img.ProductImageId }, img);
        }

        // PUT /api/admin/ProductImage
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProductImageDto dto)
        {
            var img = await _service.UpdateAsync(dto);
            return img == null ? NotFound() : Ok(img);
        }

        // PATCH /api/admin/ProductImage/{id}/primary
        [HttpPatch("{id:int}/primary")]
        public async Task<IActionResult> SetPrimary(int id)
        {
            var ok = await _service.SetPrimaryAsync(id);
            return ok ? Ok() : NotFound();
        }

        // PATCH /api/admin/ProductImage/{id}/reorder/{order}
        [HttpPatch("{id:int}/reorder/{order:int}")]
        public async Task<IActionResult> Reorder(int id, int order)
        {
            var ok = await _service.ReorderAsync(id, order);
            return ok ? Ok() : NotFound();
        }

        // DELETE /api/admin/ProductImage/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
        
    }