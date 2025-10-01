    using Boolmify.Dtos.Product;

    namespace Boolmify.Interfaces.ADminRepository;

    public interface IAdminProductImageService
    {
        Task<List<ProductImageDto>> GetByProductAsync(int productId);
        Task<ProductImageDto?> GetByIdAsync(int id);

        Task<ProductImageDto> CreateAsync(CreateProductImageDto dto);
        Task<ProductImageDto?> UpdateAsync(UpdateProductImageDto dto);
        Task<bool> DeleteAsync(int id);

        Task<bool> SetPrimaryAsync(int imageId); // ضمانت حداکثر یکی Primary
        Task<bool> ReorderAsync(int imageId, int newSortOrder);
        
        
    }