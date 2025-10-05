    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Review;
    using Boolmify.Interfaces.ADminRepository;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminReviewRepository:IAdminReviewService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public AdminReviewRepository(ApplicationDBContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ReviewDto> AddReviewAsync(CreateReviewDto dto, int id)
        {
            var review = _mapper.Map<Review>(dto);
            review.UserId = id;
            review.CreatedAt = DateTime.Now;
            
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            
            var reviewwithUser = await _context.Reviews.Include(r=>r.User)
                .FirstOrDefaultAsync(r=>r.ReviewId ==review.ReviewId);
            return _mapper.Map<ReviewDto>(reviewwithUser);
        }

        public async Task<ReviewDto?> UpdateReviewAsync(int reviewId , UpdateReviewDto dto)
        {
          var review = await _context.Reviews.Include(r=>r.User)
              .FirstOrDefaultAsync(r=>r.ReviewId == reviewId);
          
          if (review == null) return null;
          _mapper.Map(dto, review);
          review.UpdateAt = DateTime.Now;
          await _context.SaveChangesAsync();
          return _mapper.Map<ReviewDto>(review);
        }

        public async Task<List<ReviewDto>> GetAllReviewsAsync()
        {
            return await _context.Reviews.Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt).ProjectTo<ReviewDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<ReviewDto>> GetReviewAsync(int productId)
        {
            return await _context.Reviews.Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt).Include(r => r.User)
                .ProjectTo<ReviewDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
           var review = await _context.Reviews.FindAsync(reviewId);
           if (review == null) return false;
           _context.Reviews.Remove(review);
           await _context.SaveChangesAsync();
           return true;
        }
    }