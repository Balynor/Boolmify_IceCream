    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Cart;
    using Boolmify.Helper;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminCartRepository:IAdminCartService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public AdminCartRepository(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<QueryObject<CartDto>> GetAllCartsAsync(int pageNumber = 1, int pageSize = 10, bool? isActive = null)
        {
            var query = _context.Carts.Include(c=>c.Items)
                .ThenInclude(i=>i.Product).AsQueryable();
            
            if (isActive.HasValue) query = query.Where(i => i.IsActive == isActive.Value);
            
            var totalCount = await query.CountAsync();

            var carts = await query.OrderByDescending(i => i.CreatedAt)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ProjectTo<CartDto>(_mapper.ConfigurationProvider).ToListAsync();

            return new QueryObject<CartDto>
            {
                Items = carts,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            

        }

        public async Task<CartDto?> GetCartByIdAsync(int cartId)
        {
            var carts = await _context.Carts.Include(c=>c.Items)
                .ThenInclude(i=>i.Product).FirstOrDefaultAsync(i => i.CartId == cartId);
            
            return carts == null ? null : _mapper.Map<CartDto>(carts);
            
        }

        public async Task<bool> DeleteCartAsync(int cartId)
        {
            var cart = await _context.Carts.FindAsync(cartId);
            if (cart == null) return false;
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return true;
        }
    }