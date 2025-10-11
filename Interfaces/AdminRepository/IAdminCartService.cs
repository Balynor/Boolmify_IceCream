    using Boolmify.Dtos.Cart;
    using Boolmify.Helper;

    namespace Boolmify.Interfaces.ADminRepository;

    public interface IAdminCartService
    {
        Task<QueryObject<CartDto>> GetAllCartsAsync(int pageNumber =1 , int pageSize = 10, bool? isActive = null);
        
        Task<CartDto?> GetCartByIdAsync(int cartId);
        
        Task<bool> DeleteCartAsync(int  cartId);
        
       
        
    }