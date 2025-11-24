using Fest_Flow.Models;
using System.Net.Sockets;

public class Event
{
    public int Id { get; set; }

    // Foreign Key
    public int HostUserId { get; set; }
    public User HostUser { get; set; }

    public string EventTitle { get; set; }

    public string Description { get; set; }
    public string Location { get; set; }
    public string ImageUrl { get; set; } // URL to an image representing the event
    public string EventType { get; set; } // e.g., "Conference", "Workshop", "Concert"
    public int MaxAttendees { get; set; } = 100; // Default max attendees

    public string Status { get; set; } = "Pending";

    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    // Calculated field
    public TimeSpan Duration => EndDateTime - StartDateTime;

    public bool IsApproved { get; set; } = false;

    // Navigation properties
    public ICollection<Registration> Registrations { get; set; }
    public ICollection<Ticket> Tickets { get; set; }
}
