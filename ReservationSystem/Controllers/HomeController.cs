using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReservationSystem.Data;
using ReservationSystem.Models;

namespace ReservationSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        // Injecting the logger instance
        private readonly ILogger<HomeController> _logger;

        // Update the constructor to receive both DbContext and ILogger
        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // 1. Home Page - List of all upcoming events
        public async Task<IActionResult> Index()
        {
            var upcomingEvents = await _context.Events
                .Where(e => e.EventDate > DateTime.Now)
                .OrderBy(e => e.EventDate)
                .ToListAsync();

            return View(upcomingEvents);
        }

        // 2. Booking Form View (GET)
        public async Task<IActionResult> Book(int id)
        {
            var targetEvent = await _context.Events.FindAsync(id);
            if (targetEvent == null || targetEvent.AvailableSeats <= 0)
            {
                return NotFound();
            }

            var reservation = new Reservation { EventId = id, Event = targetEvent };
            return View(reservation);
        }

        // 3. Handling the Booking Form submission (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(Reservation reservation)
        {
            // 1. Fetch the event WITHOUT tracking to check its status and prevent view memory/tracking conflicts
            var targetEvent = await _context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == reservation.EventId);

            if (targetEvent == null)
            {
                return NotFound();
            }

            // Business logic validation
            if (reservation.SeatsReserved > targetEvent.AvailableSeats)
            {
                ModelState.AddModelError("SeatsReserved", $"Sorry, there are not enough seats left. Available: {targetEvent.AvailableSeats}");
            }

            if (ModelState.IsValid)
            {
                // 2. Fetch a dedicated tracked instance specifically to update and save the seats count changes
                var eventToUpdate = await _context.Events.FindAsync(reservation.EventId);
                if (eventToUpdate != null)
                {
                    eventToUpdate.AvailableSeats -= reservation.SeatsReserved;
                }

                // 3. Clear entity relationships to ensure EF treats the reservation as a completely brand new entry
                reservation.Id = 0; // Enforce database auto-increment identity
                reservation.Event = null; // Prevent entity tracking conflicts with related objects

                // 4. Safely save all changes to the database
                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Confirmation), new { id = reservation.Id });
            }

            // If validation failed, re-assign the target event data to populate the view correctly
            reservation.Event = targetEvent;
            return View(reservation);
        }
        // 4. Confirmation Screen - "Digital Ticket"
        public async Task<IActionResult> Confirmation(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // 5. Support Request Form View (GET)
        public IActionResult Contact()
        {
            return View();
        }

        // 6. Handling the Support Request submission (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(SupportRequest model)
        {
            if (ModelState.IsValid)
            {
                // Structural logging - highly appreciated by technical recruiters
                _logger.LogInformation("SUPPORT REQUEST RECEIVED: User {Email} ({Name}) submitted a ticket.", model.Email, model.FullName);
                _logger.LogInformation("TICKET DETAILS - Subject: {Subject} | Message Preview: {Message}", model.Subject, model.Message);

                try
                {
                    // Simulating asynchronous email sending operation (Mock)
                    _logger.LogInformation("Simulating SMTP connection to mail server...");
                    await Task.Delay(500);

                    _logger.LogInformation("SUCCESS: Support email successfully processed and sent to administration team.");

                    // TempData allows passing temporary success messages to the view after redirection
                    TempData["SuccessMessage"] = "Thank you! Your message has been sent successfully. Our team will contact you soon.";
                    return RedirectToAction(nameof(Contact));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "ERROR: Failed to process support request for {Email}.", model.Email);
                    ModelState.AddModelError(string.Empty, "An internal error occurred while sending your message. Please try again later.");
                }
            }

            // If validation failed, return the view with the entered data and error messages
            return View(model);
        }
    }
}