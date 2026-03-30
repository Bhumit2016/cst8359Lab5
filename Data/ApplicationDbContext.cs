using Lab5_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab5_Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Event> Events => Set<Event>();
        public DbSet<Attendee> Attendees => Set<Attendee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.Attendees)
                .WithOne(a => a.Event!)
                .HasForeignKey(a => a.EventId)
                .OnDelete(DeleteBehavior.Cascade); // required cascade delete :contentReference[oaicite:6]{index=6}
        }
    }
}