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

        private (string Title, string Message) GetNotifMessage(NotificationType type)
        {
            return type switch
            {
                NotificationType.GeneralMessage =>
                    ("پیام سیستم", "پیام جدیدی از طرف مدیریت دریافت کرده‌اید."),

                NotificationType.PaymentSucceeded =>
                    ("پرداخت موفق", "پرداخت شما با موفقیت انجام شد. از خرید شما سپاسگزاریم."),

                NotificationType.PaymentFailed =>
                    ("پرداخت ناموفق", "پرداخت شما با خطا مواجه شد. لطفاً مجدداً تلاش کنید یا با پشتیبانی تماس بگیرید."),

                NotificationType.OrderCreated =>
                    ("سفارش جدید", "سفارش شما با موفقیت ثبت شد و در حال بررسی است."),

                NotificationType.OrderStatusChanged =>
                    ("تغییر وضعیت سفارش", "وضعیت سفارش شما به‌روزرسانی شد. لطفاً جزئیات را بررسی کنید."),

                NotificationType.OrderShipped =>
                    ("سفارش ارسال شد", "سفارش شما ارسال گردید و به‌زودی تحویل داده خواهد شد."),

                NotificationType.OrderDelivered =>
                    ("تحویل سفارش", "سفارش شما با موفقیت تحویل داده شد. از اعتماد شما سپاسگزاریم."),

                NotificationType.OrderCancelled =>
                    ("لغو سفارش", "سفارش شما لغو شد. در صورت بروز مشکل با پشتیبانی تماس بگیرید."),

                NotificationType.TicketStatusChanged =>
                    ("پشتیبانی", "پیام جدیدی در تیکت پشتیبانی شما ثبت شده است."),

                NotificationType.ReviewStatusChanged =>
                    ("وضعیت نظر", "نظر شما بررسی و وضعیت آن به‌روزرسانی شد."),

                _ => ("پیام سیستم", "اعلان جدیدی از سیستم دریافت شده است.")
            };
            
        }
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
            
            await _hub.Clients.User(userId.ToString()).SendAsync("ReceiveNotification", new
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