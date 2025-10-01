    using Boolmify.Data;
    using Boolmify.Dtos.BannerDto;
    using Boolmify.Interfaces.ADminRepository;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminBannerRepository:IAdminBannerService
    {
        
        private readonly ApplicationDBContext  _context;

        public AdminBannerRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BannerDto>> GetAllBannersAsync()
        {
            return await _context.Banners.OrderByDescending(b => b.CreatedAt).Select(b => new BannerDto
            {
                BannerId = b.BannerId,
                Title = b.Title,
                ImageUrl = b.ImageUrl,
                LinkUrl = b.LinkUrl,
                IsActive = b.IsActive,
                CreatedAt = b.CreatedAt,
            }).ToListAsync();
            
        }

        public async Task<BannerDto?> GetByIdBannerAsync(int id)
        {
            return await _context.Banners.Where(b => b.BannerId == id).Select(b=>new BannerDto
            {
                BannerId = b.BannerId,
                Title = b.Title,
                ImageUrl = b.ImageUrl,
                LinkUrl = b.LinkUrl,
                IsActive = b.IsActive,
                CreatedAt = b.CreatedAt
            }).FirstOrDefaultAsync();
        }

        public async Task<BannerDto> CreateBannerAsync(CreateBannerDto dto)
        {
            var banner = new Banner
            {
                Title = dto.Title,
                ImageUrl = dto.ImageUrl,
                LinkUrl = dto.LinkUrl,
                IsActive = dto.IsActive
            };
            await _context.Banners.AddAsync(banner);
            await _context.SaveChangesAsync();
            return    await GetByIdBannerAsync(banner.BannerId) ?? throw new Exception("Failed to create banner");
        }
        

        public async Task<BannerDto?> UpdateBannerAsync(int id ,UpdateBannerDto dto)
        {
            var banner = await _context.Banners.FindAsync(id);
            
            if (banner == null) return null;
            if (!string.IsNullOrWhiteSpace(dto.Title)) banner.Title = dto.Title;
            if (!string.IsNullOrWhiteSpace(dto.ImageUrl)) banner.ImageUrl = dto.ImageUrl;
            if (!string.IsNullOrWhiteSpace(dto.LinkUrl)) banner.LinkUrl = dto.LinkUrl;
            if (dto.IsActive.HasValue) banner.IsActive = dto.IsActive.Value;
            banner.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return new BannerDto
            {
                BannerId = banner.BannerId,
                Title = banner.Title,
                ImageUrl = banner.ImageUrl,
                LinkUrl = banner.LinkUrl,
                IsActive = banner.IsActive,
                CreatedAt = banner.CreatedAt,
                UpdatedAt = banner.UpdatedAt
            };
        }

        public async Task<bool> DeleteBannerAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return false;
            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> toggleActiveBannerAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return false;
            banner.IsActive = !banner.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }
        
    }