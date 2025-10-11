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


        [HttpGet("ApprovedReviews")]
        public async Task<IActionResult> GetAllApprovedReviewsAsync([FromQuery] int pageNumber, [FromQuery] int pageSize)
        {
            var approvedReviews = await _reviewService.GetAllApprovedReviewsAsync(pageNumber, pageSize);
            if (approvedReviews == null || !approvedReviews.Any())
                return NotFound(new { message = "هیچ Review تأییدشده‌ای یافت نشد." });

            return Ok(approvedReviews);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPendingReviewsAsync([FromQuery] int pageNumber, [FromQuery] int pageSize)
        {
            var pendingReviews = await _reviewService.GetAllPendingReviewsAsync(pageNumber, pageSize);
            if (pendingReviews == null || !pendingReviews.Any())
                return NotFound(new { message = "هیچ Review در انتظار تأییدی یافت نشد." });

            return Ok(pendingReviews);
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
        [Authorize(Roles = "Admin")]
        [HttpPatch("{reviewId}/approve")]
        public async Task<IActionResult> ApproveReview(int reviewId)
        {
            var result = await _reviewService.ApproveReviewAsync(reviewId);
            if (!result)
                return NotFound(new { message = "Review پیدا نشد." });

            return Ok(new { message = "Review با موفقیت تأیید شد." });
        }
        
        [HttpPatch("{reviewId}/reject")]
        public async Task<IActionResult> RejectReviewAsync(int reviewId)
        {
            var result = await _reviewService.RejectReviewAsync(reviewId);
            if (!result)
                return NotFound(new { message = "Review پیدا نشد." });

            return Ok(new { message = "Review با موفقیت رد شد." });
        }

    }