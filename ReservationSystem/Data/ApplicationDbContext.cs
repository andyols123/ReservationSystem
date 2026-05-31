using Microsoft.EntityFrameworkCore;
using ReservationSystem.Models;

namespace ReservationSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    Id = 1,
                    Title = "Champions League Final - Fan Zone",
                    Description = "Watch the most exciting football match of the year on a giant screen.",
                    EventDate = new DateTime(2026, 06, 15, 20, 45, 0),
                    MaxSeats = 150,
                    AvailableSeats = 150
                },
                new Event
                {
                    Id = 2,
                    Title = "Epic Film Music Concert",
                    Description = "The most beautiful soundtracks by Hans Zimmer performed live by an orchestra.",
                    EventDate = new DateTime(2026, 07, 10, 19, 0, 0),
                    MaxSeats = 80,
                    AvailableSeats = 80
                },
                new Event
                {
                    Id = 3,
                    Title = "ASP.NET Core Developer Workshop",
                    Description = "Hands-on training session for .NET enthusiasts building real-world apps.",
                    EventDate = new DateTime(2026, 08, 05, 09, 0, 0),
                    MaxSeats = 25,
                    AvailableSeats = 25
                }
            );
        }
    }
}