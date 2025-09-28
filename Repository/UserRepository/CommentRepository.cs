    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.CommentsDtos;
    using Boolmify.Helper;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class CommentRepository: ICommentService
    {
        private readonly ApplicationDBContext  _Context;
        private readonly IMapper _mapper;
        public CommentRepository(ApplicationDBContext context , IMapper mapper)
        {
            _Context = context;
            _mapper = mapper;
        }
        public async Task<QueryObject<CommentDto>> GetCommentsByProductAsync(int productId, int pageNumber = 1, int pageSize = 10)
        {
            var query = _Context.Comments
                .Include(c => c.User)
                .Include(c => c.Replies)
                .Where(c => c.ProductId == productId && c.ParentCommentId == null) // فقط ریشه‌ها
                .OrderByDescending(c => c.CreatedAt)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<CommentDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new QueryObject<CommentDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<CommentDto> AddCommentAsync(CreateCommentDto dto, int userId)
        {
            var comment = _mapper.Map<Comment>(dto);
            comment.UserId = userId;
            comment.CreatedAt = DateTime.Now;

            _Context.Comments.Add(comment);
            await _Context.SaveChangesAsync();

            var fullComment = await _Context.Comments
                .Include(c => c.User)
                .FirstAsync(c => c.CommentId == comment.CommentId);

            return _mapper.Map<CommentDto>(fullComment);
        }

        public async Task<CommentDto?> UpdateUserCommentAsync(int userId, UpdateCommentDto dto)
        {
            var comment = await _Context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CommentId == dto.CommentId && c.UserId == userId);

            if (comment == null) return null;

            comment.Content = dto.Content;
            await _Context.SaveChangesAsync();

            return _mapper.Map<CommentDto>(comment);
        }

        public async Task<bool> DeleteUserCommentAsync(int userId, int commentId)
        {
            var comment = await _Context.Comments
                .FirstOrDefaultAsync(c => c.CommentId == commentId && c.UserId == userId);

            if (comment == null) return false;

            _Context.Comments.Remove(comment);
            await _Context.SaveChangesAsync();
            return true;
        }
    }