    using Boolmify.Dtos.Product;
    using Boolmify.Helper;

    namespace Boolmify.Interfaces;

    public interface IProductLandingService
    {
        Task<QueryObject<ProductListItemDto>> GetLandingCatalogAsync(ProductListQuery query);
    }