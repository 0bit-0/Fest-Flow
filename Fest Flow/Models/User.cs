using System.ComponentModel.DataAnnotations;

namespace Fest_Flow.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        [Required]
        [Phone]
        public string PhoneNo { get; set; }

        [Required]
        [EmailAddress]
        public string EmailId { get; set; }

        [Required]
        public string UserType { get; set; } // "Admin", "Host", "Attendee"

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<Event> HostedEvents { get; set; }
        public ICollection<Registration> Registrations { get; set; }
    }
}
