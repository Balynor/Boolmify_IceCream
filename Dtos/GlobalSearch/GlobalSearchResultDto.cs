    using Boolmify.Dtos.Category;
    using Boolmify.Dtos.FAQ;
    using Boolmify.Dtos.Occasion;
    using Boolmify.Dtos.Product;

    namespace Boolmify.Dtos.Global;

    public class GlobalSearchResultDto
    {
        public string  Message { get; set; }
        public List<ProductSearchDto> Products { get; set; } = new();
        public List<CategorySearchDto> Categorys { get; set; } = new();
        public List<OccasionSearchDto> Occasions { get; set; } = new();
        public List<FAQDto> FAQS { get; set; } = new();
        
    }