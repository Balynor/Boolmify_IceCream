    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.CommentsDtos;
    using Boolmify.Helper;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminCommentRepository:IAdminCommentService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public AdminCommentRepository(ApplicationDBContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<QueryObject<CommentDto>> GetAllCommentsAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Comments
                .Include(c => c.User)
                .Include(c => c.Replies)
                .OrderByDescending(c => c.CreatedAt)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<CommentDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new QueryObject<CommentDto>{
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<CommentDto?> UpdateCommentAsync(UpdateCommentDto dto)
        {
            var comment = await _context.Comments.Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CommentId == dto.CommentId);

            if (comment == null) return null;

            comment.Content = dto.Content;
            await _context.SaveChangesAsync();

            return _mapper.Map<CommentDto>(comment);
        }

        public async Task<bool> DeleteCommentAsync(int commentId)
        {
            var comment = await _context.Comments
                .Include(c => c.Replies) // تا ریپلای‌ها هم حذف بشن
                .FirstOrDefaultAsync(c => c.CommentId == commentId);

            if (comment == null) return false;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }
    }