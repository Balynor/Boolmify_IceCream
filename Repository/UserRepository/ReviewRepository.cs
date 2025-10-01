    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Review;
    using Boolmify.Helper;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class ReviewRepository:IReviewService
    {
        private readonly ApplicationDBContext  _Context;
        private readonly IMapper _mapper;

        public ReviewRepository(ApplicationDBContext context, IMapper mapper)
        {
            _Context = context;
            _mapper = mapper;
        }

        public async Task<QueryObject<ReviewDto>> GetAllReviewsAsync(int pageNumber = 1, int pageSize = 10)
        {
           var query =  _Context.Reviews
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt).AsQueryable();
           var totalCount = await query.CountAsync();
           var items = await query.Skip((pageNumber - 1) * pageSize)
               .Take(pageSize).ProjectTo<ReviewDto>(_mapper.ConfigurationProvider).ToListAsync();
           
           return new QueryObject<ReviewDto>
           {
               Items = items,
               TotalCount = totalCount,
               PageNumber = pageNumber,
               PageSize = pageSize
           };
           
                
        }

        public async Task<ReviewDto> AddReviewAsync(int userId, CreateReviewDto dto)
        {
            var review = _mapper.Map<Review>(dto);
            review.UserId = userId;
            review.CreatedAt = DateTime.Now;
            await _Context.Reviews.AddAsync(review);
            await _Context.SaveChangesAsync();
            return _mapper.Map<ReviewDto>(review);
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsForProductAsync(int productId)
        {
           var  reviews = await _Context.Reviews.Include(r=>r.User)
               .Where(r=>r.ProductId == productId).OrderByDescending(r=>r.CreatedAt).ToListAsync();
           return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
        }

        public async Task<ReviewDto?> UpdateUserReviewAsync(int userId, UpdateReviewDto dto)
        {
            var review = await _Context.Reviews
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReviewId == dto.ReviewId && r.UserId == userId);

            if (review == null) return null;

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.UpdateAt = DateTime.Now;

            await _Context.SaveChangesAsync();

            return _mapper.Map<ReviewDto>(review);
        }

        public async Task<bool> DeleteUserReviewAsync(int userId, int reviewId)
        {
          
            var review = await _Context.Reviews
                .FirstOrDefaultAsync(r => r.ReviewId == reviewId && r.UserId == userId);

            if (review == null) return false;

            _Context.Reviews.Remove(review);
            await _Context.SaveChangesAsync();
            return true;
        }
    }

   