using Microsoft.EntityFrameworkCore;

namespace Fest_Flow.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions op) : base (op)
            {  }
        public DbSet<User>Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Registration.User <-> User
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.User)
                .WithMany(u => u.Registrations)
                .HasForeignKey(r => r.Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket.User <-> User
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.User)
                .WithMany() // if you add ICollection<Ticket> in User, use .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Event.HostUser <-> User
            modelBuilder.Entity<Event>()
                .HasOne(e => e.HostUser)
                .WithMany(u => u.HostedEvents)
                .HasForeignKey(e => e.HostUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Registration.Event
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade); // This one is safe

            // Ticket.Event
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Event)
                .WithMany(e => e.Tickets)
                .HasForeignKey(t => t.EventId)
                .OnDelete(DeleteBehavior.Cascade); // This one is safe
        }

    }
}
