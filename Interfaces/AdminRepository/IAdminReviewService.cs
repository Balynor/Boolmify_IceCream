    using Boolmify.Dtos.Review;

    namespace Boolmify.Interfaces.ADminRepository;

    public interface IAdminReviewService
    {
        Task<ReviewDto> AddReviewAsync(CreateReviewDto  dto , int id);

        Task<ReviewDto?> UpdateReviewAsync(int reviewId , UpdateReviewDto dto );

        Task<List<ReviewDto>> GetAllApprovedReviewsAsync(int pageNumber, int pageSize);
        
        Task<List<ReviewDto>> GetAllPendingReviewsAsync(int pageNumber, int pageSize);
        
        Task<List<ReviewDto>> GetReviewAsync(int productID);
        
        Task<bool>DeleteReviewAsync(int reviewId);
        
        Task<bool> ApproveReviewAsync(int reviewId);
        
        Task<bool> RejectReviewAsync(int reviewId);
        
        
        
    }