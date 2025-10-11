    using System.Security.Claims;
    using Boolmify.Dtos.Ticket;
    using Boolmify.Interfaces.USerService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers.User;
    [ApiController]
    [Route("api/user/[controller]")]
    [Authorize(Roles = "User")]
    public class TicketController: ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }
        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        // GET: api/user/Allticket/
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var userId = GetUserId();
            var ticket =await _ticketService.GetAllForUserAsync(userId);
            if (ticket == null) return NotFound("Ticket not found");
            return Ok(ticket);
        }
        
        // GET: api/user/ticket/{ticketId}
        [HttpGet("{ticketId}" , Name = "GetUserTicketById")]
        public async Task<IActionResult> GetByIdAsync(int ticketId)
        {
            var userId = GetUserId();
            var ticket = await _ticketService.GetByIdForUserAsync(userId,  ticketId);
            if (ticket == null) return NotFound("Ticket not found");
            return Ok(ticket);
        }
        
        // POST: api/user/ticket
        [HttpPost]
        public async Task<IActionResult> CreateTicketAsync([FromBody]CreateTicketDto dto)
        {
            var userId = GetUserId();
            var ticketId = await _ticketService.CreateAsync(dto, userId);
            return CreatedAtRoute("GetUserTicketById" , new {ticketId }, new {ticketId});
        }


        // POST: api/user/ticket/{ticketId}/message
        [HttpPost("{ticketId}/message")]
        public async Task<IActionResult> AddMessageAsync(int ticketId ,[FromBody] CreateTicketMessageDto dto)
        {
            var userId = GetUserId();
            var message =await _ticketService.AddMessageAsync(ticketId,userId,dto);
            if (message==0) return NotFound("Message not found");
            return Ok(new {message});
        }
    }