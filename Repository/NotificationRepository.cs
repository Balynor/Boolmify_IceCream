    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos;
    using Boolmify.Hub;
    using Boolmify.Interfaces;
    using Boolmify.Models;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository;

    public class NotificationRepository:INotificationService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        private readonly IHubContext<NotificationsHub>  _hub;
        public NotificationRepository(ApplicationDBContext context, IMapper mapper , IHubContext<NotificationsHub> hub)
        {
            _context = context;
            _mapper = mapper;
            _hub = hub;
        }
        public async Task<IEnumerable<NotificationDto>> GetMyNotficationasync(int userId, int pageNumber = 1, int pageSize = 20)
        {
            var query = _context.Notifications.Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt);
            return await query.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ProjectTo<NotificationDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<bool> MarkAsReadAsynce(int userId, int notificationId)
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync
                (x=>x.NotificationId == notificationId &&  x.UserId == userId);
            
            if (notification == null) return false;
            if (!notification.IsRead)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return true;
        }

        public async Task<int> MarkAllAsReadAsynce(int userId)
        {
          var items = await _context.Notifications.Where
              (n => n.UserId == userId && !n.IsRead).ToListAsync();

          foreach (var n in items) n.IsRead = true;
          await _context.SaveChangesAsync();
          return items.Count;
          
          
        }

        public async Task CreateAsync(int userId, string title, string message, NotificationType type, int? orderId = null)
        {
            var not = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                OrderId = orderId,
                CreatedAt = DateTime.Now
            };
            _context.Notifications.Add(not);
            await _context.SaveChangesAsync();
            
            await _hub.Clients.User(userId.ToString()).SendAsync("NotificationRecived", new
            {
                not.NotificationId,
                not.Title,
                not.Message,
                Type = not.Type.ToString(),
                not.OrderId,
                not.IsRead,
                not.CreatedAt
            });
        }
    }