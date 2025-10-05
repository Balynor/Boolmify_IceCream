    using Boolmify.Dtos.CommentsDtos;
    using Boolmify.Helper;

    namespace Boolmify.Interfaces.ADminRepository;

    public interface IAdminCommentService
    {
        Task<QueryObject<CommentDto>> GetAllCommentsAsync(int pageNumber = 1, int pageSize = 10);
        Task<CommentDto?> UpdateCommentAsync(UpdateCommentDto dto);
        Task<bool> DeleteCommentAsync(int commentId);
        Task<CommentDto> AddCommentAsync(int userId, CreateCommentDto dto);
        
        Task<List<CommentDto>> GetCommentsByProductAsync(int productId);
    }