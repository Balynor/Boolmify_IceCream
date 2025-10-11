    using System.ComponentModel.DataAnnotations;
    using Boolmify.Helper;

    namespace Boolmify.Dtos.Ticket;

    public class CreateTicketMessageDto
    {
        [Required]
        public int  SenderId { get; set; }
        
        [Required]
        [StringLength(2000)]
        [DisallowUrl]
        public string Content { get; set; } = default!;
    }