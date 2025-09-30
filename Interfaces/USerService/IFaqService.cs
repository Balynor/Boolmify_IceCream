    using Boolmify.Dtos.FAQ;

    namespace Boolmify.Interfaces.USerService;

    public interface IFaqService
    {
        Task<IEnumerable<FAQDto>> GetActiveFAQsAsync();
    }