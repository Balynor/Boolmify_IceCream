    using AutoMapper;
    using Boolmify.Data;
    using Boolmify.Dtos.Order;
    using Boolmify.Interfaces;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class OrderRepository:IOrderService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        private readonly INotificationService  _notifService;
        public OrderRepository(ApplicationDBContext context,  IMapper mapper , INotificationService notifService)
        {
            _context = context;
            _mapper = mapper;
            _notifService = notifService;
        }
        public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto)
        {
          var cart = await _context.Carts.Include(c=>c.Items)
              .ThenInclude(i => i.Product).FirstOrDefaultAsync(c=>c.UserId == userId);
          if (cart == null || !cart.Items.Any()) throw new Exception("No cart found");
          var totalAmount = cart.Items.Sum(i => i.Quantity * i.Product.Price);
          var order = new Order
          {
              UserId = userId,
              RecipientName = dto.RecipientName,
              RecipientPhone = dto.RecipientPhone,
              RecipientAddress = dto.RecipientAddress,
              Status = OrderStatus.Pending,
              TotalAmount = totalAmount,
              DiscountAmount = 0, // بعداً اگر کوپن اعمال شد تغییر می‌کنه
              FinalAmouont = totalAmount,
              CreateAt = DateTime.Now,
              
              OrderItems = cart.Items.Select(i => new OrderItem
              {
                  ProductId = i.ProductId,
                  Quantity = i.Quantity,
                  UnitPrice = i.Product.Price
              }).ToList()
          };
          if (dto.DeliveryDate.HasValue)
          {
              order.RequestedDeliveryDate = dto.DeliveryDate.Value;
          }
          else
          {
              order.DeliveryDate = DateTime.Now.AddDays(1);
          }
          await _context.Orders.AddAsync(order);
          cart.Items.Clear();
          await _context.SaveChangesAsync();
          
          await _notifService.CreateAsync(
              userId: userId,
              title: "سفارش شما ثبت شد",
              message: $"سفارش #{order.OrderId} با مبلغ {order.FinalAmouont:n0} ثبت شد.",
              type: NotificationType.OrderCreated,
              orderId: order.OrderId);
          
          await _notifService.CreateAsync(
              userId: 0,
              title: "سفارش شما ثبت شد",
              message: $"سفارش #{order.OrderId} با مبلغ {order.FinalAmouont:n0} ثبت شد.",
              type: NotificationType.OrderCreated,
              orderId: order.OrderId);
          
          return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int id)
        {
            var orders = await _context.Orders.Include(o=>o.OrderItems)
                .ThenInclude(oi=>oi.Product).Where(o=>o.UserId == id).OrderByDescending(o=>o.CreateAt)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int UserId, int OrderId)
        {
            var order = await _context.Orders.Include(o=>o.OrderItems).ThenInclude(oi=>oi.Product)
                .FirstOrDefaultAsync(o=>o.UserId == UserId && o.OrderId == OrderId);
            return _mapper.Map<OrderDto?>(order);
        }
    }