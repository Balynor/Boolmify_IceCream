    using Boolmify.Dtos.Ticket;

    namespace Boolmify.Interfaces.USerService;

    public interface ITicketService
    {
        Task<IEnumerable<TicketDto>> GetUserTicketsAsync(int userId);
        Task<TicketDto?> GetTicketByIdAsync(int userId , int ticketId);
        Task<int> CreateTicketAsync(CreateTicketDto dto ,  int userId); // sakht ticket jadid
        Task<int> AddMessageAsync (int ticketId, int  userId, CreateTicketMessageDto dto); //ezafe kardan piam jadid be tiket mojod
    }