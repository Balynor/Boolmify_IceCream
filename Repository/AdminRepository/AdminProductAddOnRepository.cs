    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.AddOn;
    using Boolmify.Interfaces.ADminRepository;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.AdminRepository;

    public class AdminProductAddOnRepository:IAdminProductAddOnService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        

        public AdminProductAddOnRepository(ApplicationDBContext Context , IMapper mapper)
        {
            _context = Context;
            _mapper = mapper;
        }
        public async Task<List<ProductAddOnDto>> GetAllAsync()
        {
            return await _context.ProductAddOns.ProjectTo<ProductAddOnDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<ProductAddOnDto?> GetByIdAsync(int id)
        {
            var addon = await _context.ProductAddOns.FindAsync(id);
            return addon == null ? null : _mapper.Map<ProductAddOnDto>(addon);
        }

        public async Task<ProductAddOnDto> CreateAsync(CreateProductAddOnDto dto)
        {
            var addOn= _mapper.Map<ProductAddOn>(dto);
            await _context.ProductAddOns.AddAsync(addOn);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductAddOnDto>(addOn);
        }

        public async Task<ProductAddOnDto?> UpdateAsync(UpdateProductAddOnDto dto)
        {
            var addOn = await _context.ProductAddOns.FindAsync(dto.Id);
            if (addOn == null) return null;
            _mapper.Map(dto, addOn);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductAddOnDto>(addOn);
            
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var addOn = await _context.ProductAddOns.FindAsync(id);
            if (addOn == null) return false;
            _context.ProductAddOns.Remove(addOn);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetStockAsync(int addOnId, int newStock)
        {
           var addOn = await _context.ProductAddOns.FindAsync(addOnId);
           if (addOn == null) return false;
           addOn.Stock = newStock;
           return true;
        }

        public async Task<bool> AdjustStockAsync(int addOnId, int quantityChange)
        {
            var addOn =await _context.ProductAddOns.FindAsync(addOnId);
            if (addOn == null) return false;
            var newStock = addOn.Stock + quantityChange;
            addOn.Stock = newStock;
            return true;
        }
    }