    using Boolmify.Dtos.Review;
    using Boolmify.Helper;
    using Boolmify.Models;

    namespace Boolmify.Interfaces.USerService;
  //DtaBase
    public interface IReviewService
    {
        Task<QueryObject<ReviewDto>> GetAllReviewsAsync(int pageNumber = 1, int pageSize = 10);
        Task<ReviewDto> AddReviewAsync(int userId, CreateReviewDto dto);
        
        Task<IEnumerable<ReviewDto>> GetReviewsForProductAsync(int productId);
        
        Task<ReviewDto?> UpdateUserReviewAsync(int userId, UpdateReviewDto dto);
        
        Task<bool> DeleteUserReviewAsync(int userId, int reviewId);
    }