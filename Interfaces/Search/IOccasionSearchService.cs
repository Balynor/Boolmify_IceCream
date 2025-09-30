    using Boolmify.Dtos.Product;

    namespace Boolmify.Interfaces;

    public interface IOccasionSearchService
    {
        Task<IEnumerable<ProductSearchDto>> SearchProductsInOccasionAsync(int occasionId, string query, int take = 10);
    }