    using Boolmify.Dtos.Favorite;

    namespace Boolmify.Interfaces.ADminRepository;

    public interface IAdminFavoriteService
    {
        Task<IEnumerable<FavoriteDto>> GetAllFavoritesAsync(int pageNumber = 1, int pageSize = 10);
        
        Task<IEnumerable<FavoriteDto>> GetFavoritesByProductAsync(int productId);
        
    }