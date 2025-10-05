    using Boolmify.Data;
    using Boolmify.Dtos.FAQ;
    using Boolmify.Interfaces.USerService;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class FaqRepository: IFaqService
    {
        private readonly ApplicationDBContext  _context;

        public FaqRepository(ApplicationDBContext context)
        {
            _context =  context;
        }
        public async Task<IEnumerable<FAQDto>> GetActiveFAQsAsync()
        {
            return await _context.FAQs
                .Where(f => f.IsActive) // فقط سوالات فعال
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new FAQDto
                {
                    FaqId = f.FaqId,
                    Question = f.Question,
                    Answer = f.Answer,
                    CreatedAt = f.CreatedAt,
                    IsActive = f.IsActive
                })
                .ToListAsync();
        }
    }