    using Boolmify.Data;
    using Boolmify.Dtos.Category;
    using Boolmify.Dtos.Global;
    using Boolmify.Dtos.Occasion;
    using Boolmify.Dtos.Product;
    using Boolmify.Interfaces;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository;

    public class LandingRepository:ILandingService 
    {
        private readonly ApplicationDBContext  _Context;

        public LandingRepository(ApplicationDBContext context)
        {
            _Context = context;
        }
        public async Task<GlobalSearchResultDto> GlobalSearchAsync(string query, int take = 10)
        {
            var queryLower = query.ToLower();
             var result = new GlobalSearchResultDto();

            // محصولات
            result.Products = await _Context.Products
                .Include(p => p.Images)
                .Where(p => p.IsActive &&
                            (p.ProductName.ToLower().Contains(queryLower) ||
                             (p.Description != null && p.Description.ToLower().Contains(queryLower))))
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

            // دسته‌بندی‌ها
            result.Categorys = await _Context.Categories
                .Where(c => c.Name.ToLower().Contains(queryLower) ||
                            (c.Description != null && c.Description.ToLower().Contains(queryLower)))
                .Take(take)
                .Select(c => new CategorySearchDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    IconUrl = c.IconUrl,
                    ImageUrl = c.ImageUrl
                })
                .ToListAsync();

            // مناسبت‌ها
            result.Occasions = await _Context.Occasions
                .Where(o => o.Name.ToLower().Contains(queryLower) ||
                            (o.Description != null && o.Description.ToLower().Contains(queryLower)))
                .Take(take)
                .Select(o => new OccasionSearchDto
                {
                    OccasionId = o.OccasionId,
                    Name = o.Name,
                    IconUrl = o.IconUrl
                })
                .ToListAsync();

            // سوالات متداول
            result.FAQS = await _Context.FAQs
                .Where(f => f.Question.ToLower().Contains(queryLower) ||
                            f.Answer.ToLower().Contains(queryLower))
                .Take(take)
                .Select(f => new Dtos.FAQ.FAQDto
                {
                    FaqId = f.FaqId,
                    Question = f.Question,
                    Answer = f.Answer,
                    IsActive = f.IsActive
                })
                .ToListAsync();
            if (!result.Products.Any() && !result.Categorys.Any() && 
                !result.Occasions.Any() && !result.FAQS.Any())
            {
                return new GlobalSearchResultDto
                {
                    Message = "هیچ نتیجه‌ای یافت نشد"
                };
            }
            return result;
        }

        public async Task<IEnumerable<SuggestionDto>> GetSuggestionsAsync(string? query, int take = 5)
        {
            var suggestions = new List<SuggestionDto>();

            if (string.IsNullOrWhiteSpace(query))
            {
                // اگر هیچ چیزی وارد نشده بود → ۵ محصول رندوم
                suggestions = await _Context.Products
                    .Where(p => p.IsActive)
                    .OrderBy(r => Guid.NewGuid()) // انتخاب رندوم
                    .Take(take)
                    .Select(p => new SuggestionDto
                    {
                        Type = "Product",
                        Value = p.ProductName
                    })
                    .ToListAsync();

                return suggestions;
            }
            var queryLower = query.ToLower();

            var productsuggestions = new List<SuggestionDto>();

            // محصولات
            var productSuggestions = await _Context.Products
                .Where(p => p.IsActive &&
                            (p.ProductName.ToLower().Contains(queryLower) ||
                             (p.Description != null && p.Description.ToLower().Contains(queryLower))))
                .OrderByDescending(p => p.CreatedAt)
                .Take(take)
                .Select(p => new SuggestionDto
                {
                    Type = "Product",
                    Value = p.ProductName
                })
                .ToListAsync();

            suggestions.AddRange(productSuggestions);

            // دسته‌بندی‌ها
            var categorySuggestions = await _Context.Categories
                .Where(c => c.Name.ToLower().Contains(queryLower))
                .Take(take)
                .Select(c => new SuggestionDto
                {
                    Type = "Category",
                    Value = c.Name
                })
                .ToListAsync();

            suggestions.AddRange(categorySuggestions);

            // مناسبت‌ها
            var occasionSuggestions = await _Context.Occasions
                .Where(o => o.Name.ToLower().Contains(queryLower))
                .Take(take)
                .Select(o => new SuggestionDto
                {
                    Type = "Occasion",
                    Value = o.Name
                })
                .ToListAsync();

            suggestions.AddRange(occasionSuggestions);

            // FAQ
            var faqSuggestions = await _Context.FAQs
                .Where(f => f.Question.ToLower().Contains(queryLower))
                .Take(take)
                .Select(f => new SuggestionDto
                {
                    Type = "FAQ",
                    Value = f.Question
                })
                .ToListAsync();

            suggestions.AddRange(faqSuggestions);

            return suggestions.Take(take * 3);
        }
    }