    using System.Security.Claims;
    using Boolmify.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/shared/[controller]")]
    [Authorize(Roles = "Customer,Admin")]
    public class NotificationController:ControllerBase
    {
        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private readonly INotificationService _notifService;

        public NotificationController(INotificationService notifService)
        {
            _notifService = notifService;
        }
        // لیست نوتیف‌ها
        [HttpGet]
        public async Task<IActionResult> GetMy([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetUserId();
            var data = await _notifService.GetMyNotficationasync(userId, pageNumber, pageSize);
            return Ok(data);
        }

        // خواندن یک نوتیف
        [HttpPatch("{id}/read")]
        public async Task<IActionResult> ReadOne(int id)
        {
            var userId = GetUserId();
            var ok = await _notifService.MarkAsReadAsynce(userId, id);
            if (!ok) return NotFound("Notification not found");
            return Ok(new { message = "Marked as read" });
        }

        // خواندن همه
        [HttpPatch("read-all")]
        public async Task<IActionResult> ReadAll()
        {
            var userId = GetUserId();
            var count = await _notifService.MarkAllAsReadAsynce(userId);
            return Ok(new { message = "All marked as read", count });
        }
    }