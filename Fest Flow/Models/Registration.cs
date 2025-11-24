namespace Fest_Flow.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public string RegistrationId { get; set; }
        public int UserId { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }

        public int HostUserId { get; set; }
        public User User { get; set; }

        public DateTime RegisteredOn { get; set; } = DateTime.UtcNow;
    }
}
