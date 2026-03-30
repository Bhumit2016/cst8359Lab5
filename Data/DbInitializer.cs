using System;
using System.Linq;
using Lab5_Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5_Api.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider services)
        {
            using var context = new ApplicationDbContext(
                services.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // Creates DB + tables if missing
            context.Database.EnsureCreated();

            if (context.Events.Any())
                return;

            var e1 = new Event
            {
                Title = "Career Fair",
                Description = "Meet employers and explore opportunities.",
                Date = DateTime.Now.AddDays(7),
                Location = "College Gym"
            };

            var e2 = new Event
            {
                Title = "Tech Talk",
                Description = "Guest speaker on cloud and APIs.",
                Date = DateTime.Now.AddDays(14),
                Location = "Auditorium"
            };

            var e3 = new Event
            {
                Title = "Hack Night",
                Description = "Build something fun with your team.",
                Date = DateTime.Now.AddDays(21),
                Location = "Library"
            };

            context.Events.AddRange(e1, e2, e3);
            context.SaveChanges();

            context.Attendees.AddRange(
                new Attendee { Name = "Alice", Email = "alice@example.com", EventId = e1.Id },
                new Attendee { Name = "Bob", Email = "bob@example.com", EventId = e1.Id },

                new Attendee { Name = "Carol", Email = "carol@example.com", EventId = e2.Id },
                new Attendee { Name = "Dan", Email = "dan@example.com", EventId = e2.Id },

                new Attendee { Name = "Eva", Email = "eva@example.com", EventId = e3.Id },
                new Attendee { Name = "Frank", Email = "frank@example.com", EventId = e3.Id }
            );

            context.SaveChanges();
        }
    }
}