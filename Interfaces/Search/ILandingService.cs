    using Boolmify.Dtos.Global;

    namespace Boolmify.Interfaces;

    public interface ILandingService
    {
        Task<GlobalSearchResultDto> GlobalSearchAsync(string query, int take = 10);
        
        Task<IEnumerable<SuggestionDto>> GetSuggestionsAsync(string query, int take = 5);
        
    }