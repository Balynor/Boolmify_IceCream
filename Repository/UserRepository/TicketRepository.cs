    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Boolmify.Data;
    using Boolmify.Dtos.Ticket;
    using Boolmify.Interfaces.USerService;
    using Boolmify.Models;
    using Microsoft.EntityFrameworkCore;

    namespace Boolmify.Repository.UserRepository;

    public class TicketRepository:ITicketService
    {
        private readonly ApplicationDBContext  _context;
        private readonly IMapper _mapper;
        

        public TicketRepository(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TicketDto>> GetUserTicketsAsync(int userId)
        {
            return await _context.Tickets.Include(t => t.Messages)
                .ThenInclude(m => m.Sender).Include(t => t.User)
                .Where(t => t.UserId == userId).ProjectTo<TicketDto>(_mapper.ConfigurationProvider).ToListAsync();

        }

        public async Task<TicketDto?> GetTicketByIdAsync(int userId, int ticketId)
        {
            return await _context.Tickets.Include(t => t.Messages)
                .ThenInclude(m => m.Sender).Include(t => t.User)
                .Where(t => t.UserId == userId && t.TicketId== ticketId)
                .ProjectTo<TicketDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();

        }
        //sakht ticket aval  va avalin piam
        public async Task<int> CreateTicketAsync(CreateTicketDto dto, int userId)
        {
            var ticket = new Ticket
            {
                UserId = userId,
                OrderId = dto.OrderId,
                Subject = dto.Subject,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow,
                Messages = new List<TicketMessage>
                {
                    new TicketMessage
                    {
                        SenderId = userId,
                        Content = dto.Message,
                        CreatedAt = DateTime.UtcNow
                    }
                }
            };
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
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
            return message.TicketMessageId;
        }
    }