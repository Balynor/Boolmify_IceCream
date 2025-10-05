    using System.Security.Claims;
    using Boolmify.Dtos.Review;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminReviewController: ControllerBase
    {
        private readonly IAdminReviewService _reviewService;

        public AdminReviewController(IAdminReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReviewsAsync()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews); 
        }

        [HttpGet("{ProductId}",  Name = "GetReviewByProductId")]
        public async Task<IActionResult> GetReviewAsync( [FromRoute] int productId)
        {
            var  review = await _reviewService.GetReviewAsync(productId);
            if (review == null) return NotFound("Review not found");
            return Ok(review);
        }
       
        [HttpPost]
        public async Task<IActionResult> CreateReviewAsync([FromBody] CreateReviewDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var review = await _reviewService.AddReviewAsync(dto, userId);
            return Ok(review);
        }

        [HttpPut("{reviewId}")]
        public async Task<IActionResult> UpdateReviewAsync([FromRoute] int reviewId, [FromBody] UpdateReviewDto dto)
        {
            var reviewToUpdate = await _reviewService.UpdateReviewAsync(reviewId,dto);
            if (reviewToUpdate ==  null) return NotFound("Review not found");
            return Ok(reviewToUpdate);
        }
       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReviewAsync(int reviewId)
        {
            var  reviewToDelete = await _reviewService.DeleteReviewAsync(reviewId);
            if (!reviewToDelete) return NotFound("Review not found");
            return NoContent();
        }
    }