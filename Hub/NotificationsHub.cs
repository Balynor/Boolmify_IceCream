    using System.Security.Claims;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;

    namespace Boolmify.Hub;
    [Authorize]
    public class NotificationsHub:Microsoft.AspNetCore.SignalR.Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = Context.User?.FindFirstValue(ClaimTypes.Role);
            if (!string.IsNullOrEmpty(userId))
                await Groups.AddToGroupAsync(Context.ConnectionId , $"user_{userId}");
            if (!string.IsNullOrEmpty(role) && role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                await Groups.AddToGroupAsync(Context.ConnectionId , "admins");
            
            await base.OnConnectedAsync();
        }

        public async Task SendToUser(string userId, object notification)
        {
            await Clients.Group($"user_{userId}")
                .SendAsync("ReceiveNotification", notification);
        }

        public async Task SendToAdmin(object notification)
        {
            await Clients.Group("admin")
                .SendAsync("ReceiveNotification", notification);
        }

        public async Task SendToAll(object notification)
        {
            await Clients.All.SendAsync("ReceiveNotification", notification);
        }
    }