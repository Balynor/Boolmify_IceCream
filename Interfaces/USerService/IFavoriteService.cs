    using Boolmify.Dtos.Favorite;
    using Boolmify.Models;

    namespace Boolmify.Interfaces.USerService;

    public interface IFavoriteService
    {
        Task<bool> ToggleFavoriteAsync(int userId, int productId);
        
        Task<bool> IsFavoriteAsync(int userId, int productId);
        
        Task<IEnumerable<FavoriteDto>> GetFavoritesAsync(int userId);
    }