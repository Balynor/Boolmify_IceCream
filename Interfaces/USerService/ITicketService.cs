    using Boolmify.Dtos.Ticket;

    namespace Boolmify.Interfaces.USerService;

    public interface ITicketService
    {
        Task<IEnumerable<TicketDto>> GetAllForUserAsync(int userId);
        Task<TicketDto?> GetByIdForUserAsync(int userId , int ticketId);
        Task<int> CreateAsync(CreateTicketDto dto ,  int userId); // sakht ticket jadid
        Task<int> AddMessageAsync (int ticketId, int  userId, CreateTicketMessageDto dto); //ezafe kardan piam jadid be tiket mojod
    }