    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Favorite;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class FavoriteRepository:IFavoriteService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public FavoriteRepository(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<bool> ToggleFavoriteAsync(int userId, int productId)
        {
          var existing = await _context.Favorites.
              FirstOrDefaultAsync(f=>f.UserId == userId && f.ProductId == productId);

          if (existing != null)
          {
              _context.Favorites.Remove(existing);
          }
          else
          {
              var favorite = new Favorite
              {
                  UserId = userId,
                  ProductId = productId,
                  CreatedAt = DateTime.Now

              };
              await _context.Favorites.AddAsync(favorite);
              
          }
          return await _context.SaveChangesAsync() > 0;
        }
        //برای چک‌کردن توی UI که مثلا دکمه Like روشن باشه یا نه
        public async Task<bool> IsFavoriteAsync(int userId, int productId)
        {
          return await _context.Favorites.AnyAsync(f => f.UserId == userId && f.ProductId == productId);
        }

        public async Task<IEnumerable<FavoriteDto>> GetFavoritesAsync(int userId)
        {
            return await _context.Favorites.Where(f => f.UserId == userId)
                .Include(f => f.Product).ThenInclude(p => p.Images)
                .OrderByDescending(f => f.CreatedAt)
                .ProjectTo<FavoriteDto>(_mapper.ConfigurationProvider).ToListAsync();
        }
    }