    using Boolmify.Dtos;
    using Boolmify.Models;

    namespace Boolmify.Interfaces;

    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetMyNotficationasync(int userId , int pageNumber =1 , int pageSize =20);
        Task<bool> MarkAsReadAsynce(int userId , int notificationId);
        Task<int> MarkAllAsReadAsynce(int userId);
        
        
        //system
        Task CreateAsync (int userId , string title , string message , Models.NotificationType type , int? orderId = null);
        
        
    }