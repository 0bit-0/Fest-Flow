using Fest_Flow.Models;

namespace Fest_Flow.ViewModels
{
    public class AttendeePageViewModel
    {
        public User User { get; set; }

        // All Events
        public List<Event> AllEvents { get; set; }
        public List<Event> UpcomingEvents { get; set; }
        public List<Event> OngoingEvents { get; set; }
        public List<Event> PastEvents { get; set; }

        // User's Events
        public List<Registration> UserRegistrations { get; set; }
        public List<Event> RegisteredEvents { get; set; }
        public List<Event> UpcomingRegisteredEvents { get; set; }
        public List<Event> PastRegisteredEvents { get; set; }
        public List<Event> AvailableEvents { get; set; }
        public List<Ticket> UserTickets { get; set; }

        // Statistics
        public int TotalRegisteredEvents { get; set; }
        public int UpcomingEventsCount { get; set; }
        public int CompletedEventsCount { get; set; }
        public int AvailableEventsCount { get; set; }
    }
}