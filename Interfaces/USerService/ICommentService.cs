    using Boolmify.Dtos.CommentsDtos;
    using Boolmify.Helper;

    namespace Boolmify.Interfaces.USerService;

    public interface ICommentService
    {
        Task<QueryObject<CommentDto>> GetCommentsByProductAsync(int productId, int pageNumber = 1, int pageSize = 10);
        Task<CommentDto> AddCommentAsync(CreateCommentDto dto, int userId);
        Task<CommentDto?> UpdateUserCommentAsync(int userId, UpdateCommentDto dto);
        Task<bool> DeleteUserCommentAsync(int userId, int commentId);
    }