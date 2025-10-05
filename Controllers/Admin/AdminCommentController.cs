    using System.Security.Claims;
    using Boolmify.Dtos.CommentsDtos;
    using Boolmify.Helper;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminCommentController: ControllerBase
    {
        private readonly IAdminCommentService _commentService;

        public AdminCommentController(IAdminCommentService commentService)
        {
         _commentService = commentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCommentsAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var comment = await _commentService.GetAllCommentsAsync(pageNumber, pageSize);
            return Ok(comment);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCommentAsync([FromBody] UpdateCommentDto dto)
        {
           var updated =await _commentService.UpdateCommentAsync(dto);
           if (updated ==  null) return BadRequest("Comment not found");
           return Ok(updated);
        }

        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteCommentAsync(int commentId)
        {
           var success = await _commentService.DeleteCommentAsync(commentId);
           if (!success) return BadRequest("Comment not found");
            return NoContent();
            
        }
        
        [HttpPost]
        public async Task<IActionResult> AddComment([FromBody] CreateCommentDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _commentService.AddCommentAsync(userId, dto);
            return Ok(result);
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetCommentsForProduct(int productId)
        {
            var comments = await _commentService.GetCommentsByProductAsync(productId);
            return Ok(comments);
        }
    }