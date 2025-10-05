    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Product;
    using Boolmify.Helper;
    using Boolmify.Interfaces;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository;

    public class ProductLandingRepository:IProductLandingService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public ProductLandingRepository(ApplicationDBContext context ,  IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<QueryObject<ProductListItemDto>> GetLandingCatalogAsync(ProductListQuery query)
        {
           var q= _context.Products.AsNoTracking()
               .Include(src => src.Images).AsQueryable();
           //filter gheimat
           if(query.MinPrice.HasValue) q = q.Where(p=>p.Price >= query.MinPrice.Value);
           
           if(query.MaxPrice.HasValue) q = q.Where(p=>p.Price <= query.MaxPrice.Value);
           
           if(query.Arrangement.HasValue) q = q.Where(p=>p.ArrangementType ==  query.Arrangement.Value);

           q = (query.Sort?.ToLowerInvariant()) switch
           {
               "price_asc" => q.OrderBy(p => p.Price),
               "price_desc" => q.OrderByDescending(p => p.Price),
               "most_viewed" => q.OrderByDescending(p => p.ViewsCount),
               "best_selling" => q.OrderByDescending(p => p.SalesCount),
               _ => q.OrderByDescending(p => p.CreatedAt)
           };
           var total = await q.CountAsync();
           var items = await q.Skip((query.PageNumber - 1) * query.PageSize)
               .Take(query.PageSize).ProjectTo<ProductListItemDto>(_mapper.ConfigurationProvider).ToListAsync();
           return new QueryObject<ProductListItemDto>
           {
               Items = items,
               TotalCount = total,
               PageNumber = query.PageNumber,
               PageSize = query.PageSize
           };

        }
    }