    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Review;
    using Boolmify.Helper;
    using Boolmify.Interfaces;
    using Boolmify.Interfaces.ADminRepository;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminReviewRepository:IAdminReviewService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        private readonly INotificationService _notifService;

        public AdminReviewRepository(ApplicationDBContext context , IMapper mapper ,  INotificationService notifService)
        {
            _context = context;
            _mapper = mapper;
            _notifService = notifService;
        }
        public async Task<ReviewDto> AddReviewAsync(CreateReviewDto dto, int id)
        {
            var review = _mapper.Map<Review>(dto);
            review.UserId = id;
            review.CreatedAt = DateTime.Now;
           review.Status = ReviewStatus.Approved;
            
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
          review.Status = ReviewStatus.Approved;
          await _context.SaveChangesAsync();
          return _mapper.Map<ReviewDto>(review);
        }

        public async Task<List<ReviewDto>> GetAllApprovedReviewsAsync(int pageNumber, int pageSize)
        {
            var query = _context.Reviews
                .Include(r => r.User)
                .Where(r => r.Status == ReviewStatus.Approved) 
                .OrderByDescending(r => r.CreatedAt)
                .AsQueryable();

            var approvedReviews = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<ReviewDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return approvedReviews;
        }

        public async Task<List<ReviewDto>> GetAllPendingReviewsAsync(int pageNumber, int pageSize)
        {
            var query = _context.Reviews
                .Include(r => r.User)
                .Where(r => r.Status == ReviewStatus.Pending) 
                .OrderByDescending(r => r.CreatedAt)
                .AsQueryable();

            var pendingReviews = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<ReviewDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return pendingReviews;
        }

        public async Task<List<ReviewDto>> GetReviewAsync(int productId)
        {
            return await _context.Reviews.Where(r => r.ProductId == productId && r.Status == ReviewStatus.Approved)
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

        public async Task<bool> ApproveReviewAsync(int reviewId)
        {
            
            var review = await _context.Reviews.Include(r=>r.User)
                .FirstOrDefaultAsync(r=>r.ReviewId==reviewId);
            if (review == null) return false;
            review.Status = ReviewStatus.Approved;
            review.UpdateAt = DateTime.Now;
            await _context.SaveChangesAsync();
            await _notifService.CreateAsync(review.UserId, "Taeid nazar shoma",
                $"Nazar shoma darbare mahsoul '{review.Product?.ProductName ?? "namashkhas"}' taeed shod ",
                NotificationType.ReviewStatusChanged);
            return true;

        }

        public async Task<bool> RejectReviewAsync(int reviewId)
        {
            var review = await _context.Reviews.Include(r=>r.User)
                .FirstOrDefaultAsync(r=>r.ReviewId==reviewId);
            if (review == null) return false;

            review.Status = ReviewStatus.Rejected;
            review.UpdateAt = DateTime.Now;
            await _context.SaveChangesAsync();
            await _notifService.CreateAsync(review.UserId, "Rad shodan nazar shoma",
                $"Moteassefane nazar shoma darbare mahsoul '{review.Product?.ProductName ?? "namashkhas"}' rad shod ❌",
                NotificationType.ReviewStatusChanged);
            return true;
        }
    }