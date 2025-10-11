    using AutoMapper;
    using Boolmify.Data;
    using Boolmify.Dtos.Cart;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class CartRepository:ICartService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;

        public CartRepository(ApplicationDBContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<CartDto> GetCartByUserIdAsync(int id)
        {
           var cart =await _context.Carts.Include(c=>c.Items).ThenInclude(i=>i.Product)
               .FirstOrDefaultAsync(c=>c.UserId == id);
           if (cart == null)
           {
               cart = new Cart { UserId = id };
               await _context.Carts.AddAsync(cart);
               await _context.SaveChangesAsync();
           }
           return _mapper.Map<CartDto>(cart);
        }

        public async Task<CartDto> AddToCartAsync(int UserId, int ProductId, int Quantity)
        {
            var cart = await _context.Carts.Include(c=>c.Items)
                .FirstOrDefaultAsync(i=>i.UserId == UserId);
            if (cart == null)
            {
              cart = new Cart { UserId = UserId };
                await _context.Carts.AddAsync(cart);
            }
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += Quantity;
            }
            else
            {
                cart.Items.Add(new  CartItem
                {
                    ProductId = ProductId,
                    Quantity = Quantity
                });
            }
            await _context.SaveChangesAsync();
            return _mapper.Map<CartDto>(cart);
        }

        public async Task<CartDto> RemoveFromCartAsync(int UserId, int ProductId )
        {
            var cart = await _context.Carts.Include(c=>c.Items)
                .FirstOrDefaultAsync(i=>i.UserId == UserId);
            
            if (cart == null) throw new Exception("Cart not found");
            
            var item = cart.Items.FirstOrDefault(i => i.ProductId == ProductId);
            if (item == null) throw new Exception("Item not found");
            
           cart.Items.Remove(item);
           
            await _context.SaveChangesAsync();
            return _mapper.Map<CartDto>(cart);

        }

        public async Task<CartDto> UpdateQuantityAsync(int UserId, int ProductId, int Quantity)
        {
            var cart = await _context.Carts.Include(c=>c.Items)
                .FirstOrDefaultAsync(i=>i.UserId == UserId);
            
            if (cart == null) throw new Exception("Cart not found");
            
            var item = cart.Items.FirstOrDefault(i => i.ProductId == ProductId);
            if (item == null)  throw new Exception("Item not found");
            
            item.Quantity = Quantity;
            await _context.SaveChangesAsync();
            return _mapper.Map<CartDto>(cart);
           
        }

        
    }