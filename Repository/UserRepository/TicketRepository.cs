    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Ticket;
    using Boolmify.Interfaces;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class TicketRepository:ITicketService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        private readonly INotificationService _notifService;

        public TicketRepository(ApplicationDBContext context, IMapper mapper , INotificationService notifService)
        {
            _context = context;
            _mapper = mapper;
            _notifService = notifService;
            
        }
        public async Task<IEnumerable<TicketDto>> GetAllForUserAsync(int userId)
        {
            return await _context.Tickets.Include(t => t.Messages)
                .ThenInclude(m => m.Sender).Include(t => t.User)
                .Where(t => t.UserId == userId).ProjectTo<TicketDto>(_mapper.ConfigurationProvider).ToListAsync();

        }

        public async Task<TicketDto?> GetByIdForUserAsync(int userId, int ticketId)
        {
            return await _context.Tickets.Include(t => t.Messages)
                .ThenInclude(m => m.Sender).Include(t => t.User)
                .Where(t => t.UserId == userId && t.TicketId== ticketId)
                .ProjectTo<TicketDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();

        }
        //sakht ticket aval  va avalin piam
        public async Task<int> CreateAsync(CreateTicketDto dto, int userId)
        {
            var ticket = new Ticket
            {
                UserId = userId,
                OrderId = dto.OrderId,
                Subject = dto.Subject,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.Now,
                Messages = new List<TicketMessage>
                {
                    new TicketMessage
                    {
                        SenderId = userId,
                        Content = dto.Message,
                        CreatedAt = DateTime.Now
                    }
                }
            };
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            await _notifService.CreateAsync(
                userId: userId,
                title: "Ticket jadid sabt shod",
                message: $"Ticket jadid ba subject '{ticket.Subject}' sakhte shod.",
                type: NotificationType.TicketStatusChanged
            );
            return ticket.TicketId;
        }
        //ezafe kardan piam jadid be ticket mojod
        public async Task<int> AddMessageAsync(int ticketId, int userId, CreateTicketMessageDto dto)
        {
            var ticket = await _context.Tickets.
                FirstOrDefaultAsync(t => t.TicketId == ticketId && t.UserId == userId);
            if (ticket == null) return 0;
            var message = new TicketMessage
            {
                TicketId = ticketId,
                SenderId = userId,
                Content = dto.Content,
                CreatedAt = DateTime.Now
            };
            _context.TicketMessages.Add(message);
            await _context.SaveChangesAsync();
            await _notifService.CreateAsync(
                userId: userId,
                title: "پیام جدید در تیکت شما",
                message: $"پیام جدیدی به تیکت '{ticket.Subject}' اضافه شد.",
                type: NotificationType.TicketStatusChanged
            );
            await _notifService.CreateAsync(
                userId: 0,
                title:"تیکت جدید یا پاسخ جدید",
                message : $"کاربر {userId} پیامی جدید در تیکت '{ticket.Subject}' ارسال کرده است.",
                type: NotificationType.TicketStatusChanged
            );
            return message.TicketMessageId;
        }
    }