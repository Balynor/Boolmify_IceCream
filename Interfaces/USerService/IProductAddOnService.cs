    using Boolmify.Dtos.AddOn;

    namespace Boolmify.Interfaces.USerService;

    public interface IProductAddOnService
    {
        // کاربر فقط می‌تونه AddOnهای فعال رو ببینه
        Task<List<ProductAddOnDto>> GetAddOnProductAsync(int productId);
    }