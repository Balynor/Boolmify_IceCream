    using System.ComponentModel.DataAnnotations;
    using Boolmify.Helper;

    namespace Boolmify.Dtos.Ticket;

    public class CreateTicketDto
    {
        [Required]
        public int  UserId { get; set; }
        
        public int? OrderId { get; set; } // اجباری نیست، ممکنه تیکت عمومی باشه

        [Required]
        [StringLength(100)]
        [DisallowUrl]
        public string Subject { get; set; } = default!;

        [Required]
        [StringLength(1000)]
        [DisallowUrl]
        public string Message { get; set; } = default!;
        
        
    }