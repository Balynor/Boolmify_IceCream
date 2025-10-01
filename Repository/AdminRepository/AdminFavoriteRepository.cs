    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Favorite;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminFavoriteRepository:IAdminFavoriteService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        
        public AdminFavoriteRepository(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<FavoriteDto>> GetAllFavoritesAsync(int pageNumber = 1, int pageSize = 10)
        {
            return await _context.Favorites.Include(f => f.Product)
                .ThenInclude(p => p.Images).Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ProjectTo<FavoriteDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<IEnumerable<FavoriteDto>> GetFavoritesByProductAsync(int productId)
        {
            return await _context.Favorites
                .Where(f => f.ProductId == productId)
                .Include(f => f.Product)
                .ThenInclude(p => p.Images)
                .Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt)
                .ProjectTo<FavoriteDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
    }