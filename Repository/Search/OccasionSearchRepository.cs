    using Boolmify.Data;
    using Boolmify.Dtos.Product;
    using Boolmify.Interfaces;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository;

    public class OccasionSearchRepository: IOccasionSearchService
    {
        private readonly ApplicationDBContext  _context;

        public OccasionSearchRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ProductSearchDto>> SearchProductsInOccasionAsync(int occasionId, string query, int take = 10)
        {
            var queryLower = query.ToLower();

            return await _context.ProductOccasions
                .Where(po => po.OccasionId == occasionId &&
                             po.Product.IsActive &&
                             (po.Product.ProductName.ToLower().Contains(queryLower) ||
                              (po.Product.Description != null && po.Product.Description.ToLower().Contains(queryLower))))
                .Select(po => new ProductSearchDto
                {
                    ProductId = po.ProductId,
                    ProductName = po.Product.ProductName,
                    Price = po.Product.Price,
                    DiscountPrice = po.Product.DiscountPrice,
                    ImageUrls = po.Product.Images.Select(i => i.ImageUrl).ToList()
                })
                .OrderByDescending(p => p.ProductId)
                .Take(take)
                .ToListAsync();
        }
    }