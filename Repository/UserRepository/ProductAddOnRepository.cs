    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.AddOn;
    using Boolmify.Interfaces.USerService;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class ProductAddOnRepository:IProductAddOnService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public ProductAddOnRepository(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<ProductAddOnDto>> GetAddOnProductAsync(int productId)
        {
            
            //.Where(addon => addon.Stock > 0)((faghat mosbat))
            return await _context.ProductAddOnMaps.Where(x => x.ProductId == productId)
                .Select(x => x.ProductAddOn).Where(addon => addon.Stock > 0)
                .ProjectTo<ProductAddOnDto>(_mapper.ConfigurationProvider).ToListAsync();
        }
    }