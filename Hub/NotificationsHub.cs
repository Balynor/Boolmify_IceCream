    using Microsoft.AspNetCore.Authorization;

    namespace Boolmify.Hub;
    [Authorize]
    public class NotificationsHub:Microsoft.AspNetCore.SignalR.Hub
    {
        
    }