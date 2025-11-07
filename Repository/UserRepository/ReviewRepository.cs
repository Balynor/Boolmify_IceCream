    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Review;
    using Boolmify.Helper;
    using Boolmify.Interfaces;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class ReviewRepository:IReviewService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        private readonly INotificationService _notifService;

        public ReviewRepository(ApplicationDBContext context, IMapper mapper ,  INotificationService notifService)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<QueryObject<ReviewDto>> GetAllReviewsAsync(int pageNumber = 1, int pageSize = 10)
        {
           var query =  _context.Reviews
                .Include(r => r.User).Where(r=>r.Status == ReviewStatus.Approved)
                .OrderByDescending(r => r.CreatedAt).AsNoTracking().AsQueryable();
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
            review.Status = ReviewStatus.Pending;

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            
            await _notifService.CreateAsync(
                userId: 0,
                title: "نظر جدید ثبت شد",
                message: $"کاربر {userId} نظری برای محصول #{review.ProductId} ارسال کرده است.",
                type: NotificationType.ReviewStatusChanged
            );
            return _mapper.Map<ReviewDto>(review);
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsForProductAsync(int productId)
        {
           var  reviews = await _context.Reviews.Include(r=>r.User)
               .Where(r=>r.ProductId == productId && r.Status == ReviewStatus.Approved)
               .OrderByDescending(r=>r.CreatedAt).AsNoTracking().ToListAsync();
           return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
        }

        public async Task<ReviewDto?> UpdateUserReviewAsync(int userId, UpdateReviewDto dto)
        {
            
            if(string.IsNullOrWhiteSpace(dto.Comment))
                throw new ArgumentException("متن نظر نمی‌تواند خالی باشد.");
            
            var review = await _context.Reviews
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.ReviewId == dto.ReviewId && r.UserId == userId);

            if (review == null) return null;
            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.UpdateAt = DateTime.Now;
            review.Status = ReviewStatus.Pending;
            
            await _context.SaveChangesAsync();
            
            await _notifService.CreateAsync(
                userId: 0,
                title: "ویرایش نظر کاربر",
                message: $"کاربر {userId} نظر خود را برای محصول #{review.ProductId} ویرایش کرده است.",
                type: NotificationType.ReviewStatusChanged
            );

            return _mapper.Map<ReviewDto>(review);
        }

        public async Task<bool> DeleteUserReviewAsync(int userId, int reviewId)
        {
          
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ReviewId == reviewId && r.UserId == userId);

            if (review == null) return false;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            
            await _notifService.CreateAsync(
                userId: 0,
                title: "حذف نظر",
                message: $"کاربر {userId} نظر خود را برای محصول #{review.ProductId} حذف کرد.",
                type: NotificationType.ReviewStatusChanged
            );
            
            return true;
        }
    }

   