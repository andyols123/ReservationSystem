using System.ComponentModel.DataAnnotations;

namespace ReservationSystem.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        // Unique short ticket code displayed to the user instead of the database ID
        public string ReservationTicketNumber { get; set; } = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Number of seats is required.")]
        [Range(1, 10, ErrorMessage = "You can reserve a maximum of 10 seats at once.")]
        [Display(Name = "Seats to Reserve")]
        public int SeatsReserved { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign Key and navigation property to Event
        public int EventId { get; set; }
        public Event? Event { get; set; }
    }
}