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
        [HttpGet("GetAllComments")]
        public async Task<IActionResult> GetAllCommentsAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var comment = _commentService.GetAllCommentsAsync(pageNumber, pageSize);
            return Ok(comment);
        }

        [HttpPut("UpdateComment")]
        public async Task<IActionResult> UpdateCommentAsync([FromBody] UpdateCommentDto dto)
        {
           var updated =await _commentService.UpdateCommentAsync(dto);
           if (updated ==  null) return BadRequest("Comment not found");
           return Ok(updated);
        }

        [HttpDelete("DeleteComment")]
        public async Task<IActionResult> DeleteCommentAsync(int commentId)
        {
           var success = await _commentService.DeleteCommentAsync(commentId);
           if (!success) return BadRequest("Comment not found");
            return NoContent();
            
        }
    }