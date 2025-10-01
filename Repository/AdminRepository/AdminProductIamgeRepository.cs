    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Product;
    using Boolmify.Interfaces.ADminRepository;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminProductIamgeRepository:IAdminProductImageService
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public AdminProductIamgeRepository(ApplicationDBContext context, IMapper mapper , IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
            
        }
        public async Task<List<ProductImageDto>> GetByProductAsync(int productId)
        {
            return await _context.ProductImages
                .Where(pi => pi.ProductId == productId)
                .OrderBy(pi => pi.SortOrder)
                .ProjectTo<ProductImageDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<ProductImageDto?> GetByIdAsync(int id)
        {
            var entity = await _context.ProductImages.FindAsync(id);
            return entity == null ? null : _mapper.Map<ProductImageDto>(entity);
        }

        public async Task<ProductImageDto> CreateAsync(CreateProductImageDto dto)
        {
            var entity = _mapper.Map<ProductImage>(dto);

            if (dto.IsPrimary)
            {
                // همه Primaryهای قبلی این محصول را false کن
                await _context.ProductImages
                    .Where(pi => pi.ProductId == dto.ProductId && pi.IsPrimary)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsPrimary, false));
            }

            _context.ProductImages.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductImageDto>(entity);
        }

        public async Task<ProductImageDto?> UpdateAsync(UpdateProductImageDto dto)
        {
            var entity = await _context.ProductImages.FindAsync(dto.ProductImageId);
            if (entity == null) return null;

            // اگر می‌خواهد Primary شود، بقیه را false کن
            if (dto.IsPrimary == true)
            {
                await _context.ProductImages
                    .Where(pi => pi.ProductId == entity.ProductId && pi.IsPrimary)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsPrimary, false));
            }

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductImageDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.ProductImages.FindAsync(id);
            if (entity == null) return false;

            _context.ProductImages.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetPrimaryAsync(int imageId)
        {
            var entity = await _context.ProductImages.FindAsync(imageId);
            if (entity == null) return false;

            await _context.ProductImages
                .Where(pi => pi.ProductId == entity.ProductId && pi.IsPrimary)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsPrimary, false));

            entity.IsPrimary = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReorderAsync(int imageId, int newSortOrder)
        {
            var entity = await _context.ProductImages.FindAsync(imageId);
            if (entity == null) return false;

            entity.SortOrder = newSortOrder;
            await _context.SaveChangesAsync();
            return true;
        }

     
    }