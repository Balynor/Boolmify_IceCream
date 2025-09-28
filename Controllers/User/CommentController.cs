    using System.Security.Claims;
    using Boolmify.Dtos.CommentsDtos;
    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
        [ApiController]
        [Route("Api/User/Comments")]
    public class CommentController: ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }
        
        [AllowAnonymous]
        [HttpGet("Product/{productId}")]
        public async Task<IActionResult> GetByProduct(int productId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var comments = await _commentService.GetCommentsByProductAsync(productId, pageNumber, pageSize);
            return Ok(comments);
        }

        // POST /api/Comment
        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCommentDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var comment = await _commentService.AddCommentAsync(dto, userId);
            return Ok(comment);
        }

        // PUT /api/Comment/5
        [Authorize(Roles = "Customer")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCommentDto dto)
        {
            if (id != dto.CommentId) return BadRequest("Id mismatch");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var updated = await _commentService.UpdateUserCommentAsync(userId, dto);

            if (updated == null) return NotFound("Comment not found or not yours");
            return Ok(updated);
        }

        // DELETE /api/Comment/5
        [Authorize(Roles = "Customer")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var success = await _commentService.DeleteUserCommentAsync(userId, id);

            if (!success) return NotFound("Comment not found or not yours");
            return NoContent();
        }
    }
    