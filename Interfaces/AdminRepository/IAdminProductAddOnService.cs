    using Boolmify.Dtos.AddOn;

    namespace Boolmify.Interfaces.ADminRepository;

    public interface IAdminProductAddOnService
    {
        Task<List<ProductAddOnDto>> GetAllAsync();
        Task<ProductAddOnDto?> GetByIdAsync(int id);
        Task<ProductAddOnDto> CreateAsync(CreateProductAddOnDto dto);
        Task<ProductAddOnDto?> UpdateAsync(UpdateProductAddOnDto dto);
        Task<bool> DeleteAsync(int id);

        // مدیریت موجودی
        Task<bool> SetStockAsync(int addOnId, int newStock);
        Task<bool> AdjustStockAsync(int addOnId, int quantityChange);
    }