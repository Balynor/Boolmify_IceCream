    using Boolmify.Data;
    using Boolmify.Dtos.Product;
    using Boolmify.Interfaces;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository;

    public class CategorySearchRepository:ICategorySearchService
    {
        private readonly ApplicationDBContext  _Context;

        public CategorySearchRepository(ApplicationDBContext context)
        {
            _Context = context;
        }
        public async Task<IEnumerable<ProductSearchDto>> SearchProductsInCategoryAsync(int categoryId, string query, int take = 10)
        {
            var queryLower = query.ToLower();

            // همه زیر‌دسته‌ها رو هم بگیریم
            var categoryIds = await _Context.Categories
                .Where(c => c.CategoryId == categoryId || c.ParentId == categoryId)
                .Select(c => c.CategoryId)
                .ToListAsync();

            return await _Context.Products
                .Where(p => p.IsActive 
                            && categoryIds.Contains(p.CategoryId)
                            && (p.ProductName.ToLower().Contains(queryLower) 
                                || (p.Description != null && p.Description.ToLower().Contains(queryLower))))
                .OrderByDescending(p => p.CreatedAt)
                .Take(take)
                .Select(p => new ProductSearchDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    DiscountPrice = p.DiscountPrice,
                    ImageUrls = p.Images.Select(i => i.ImageUrl).ToList()
                })
                .ToListAsync();

        }
    }