namespace Fest_Flow.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string TicketCode { get; set; } // Unique code/QR for entry
        public DateTime IssuedOn { get; set; } = DateTime.UtcNow;

        public bool IsUsed { get; set; } = false;
    }
}
