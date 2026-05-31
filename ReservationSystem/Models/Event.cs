using System.ComponentModel.DataAnnotations;

namespace ReservationSystem.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event title is required.")]
        [StringLength(100)]
        [Display(Name = "Event Title")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Date and Time")]
        public DateTime EventDate { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Number of seats must be between 1 and 1000.")]
        [Display(Name = "Maximum Capacity")]
        public int MaxSeats { get; set; }

        [Required]
        [Display(Name = "Available Seats")]
        public int AvailableSeats { get; set; }

        // Relationship: One event can have many reservations
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}