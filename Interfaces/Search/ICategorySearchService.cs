    using Boolmify.Dtos.Product;

    namespace Boolmify.Interfaces;

    public interface ICategorySearchService
    {
        Task<IEnumerable<ProductSearchDto>> SearchProductsInCategoryAsync(int categoryId, string query, int take = 10);
    }