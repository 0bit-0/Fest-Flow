
using Fest_Flow.Models;

namespace Fest_Flow.ViewModels
{
    public class HostDashboardViewModel
    {
        public User User { get; set; }
        public List<Event> Events { get; set; } = new List<Event>();
        public int TotalEvents { get; set; }
        public int UpcomingEventsCount { get; set; }
        public int TotalAttendeesCount { get; set; }
        public int CompletedEventsCount { get; set; }
        public List<Event> RecentEvents { get; set; } = new List<Event>();
        public List<RegistrationSummary> RegistrationStats { get; set; } = new List<RegistrationSummary>();
    }
}