// File: Event.cs
// Description: Model representing an event and related operations. Encapsulates event properties and behaviors.

using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Event model - demonstrates ENCAPSULATION
    /// High cohesion: This class only handles event-related data
    /// </summary>
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Event name is required")]
        [StringLength(200)]
        public string EventName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty; // Music, Sports, Technology, Arts, etc.

        [Required(ErrorMessage = "Event date is required")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Event time is required")]
        public TimeSpan EventTime { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Venue is required")]
        [StringLength(200)]
        public string Venue { get; set; } = string.Empty;

        [Required(ErrorMessage = "Total seats is required")]
        [Range(1, 100000, ErrorMessage = "Total seats must be between 1 and 100,000")]
        public int TotalSeats { get; set; }

        public int AvailableSeats { get; set; }

        [Required(ErrorMessage = "Ticket price is required")]
        [Range(0, 1000000, ErrorMessage = "Ticket price must be between 0 and 1,000,000")]
        public decimal TicketPrice { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public int OrganizerId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Computed properties - demonstrates encapsulation
        public int SoldSeats => TotalSeats - AvailableSeats;

        public decimal OccupancyPercentage => TotalSeats > 0 ? (SoldSeats * 100.0m / TotalSeats) : 0;

        public bool IsSoldOut => AvailableSeats <= 0;

        public string EventDateTime => $"{EventDate:yyyy-MM-dd} at {EventTime:hh\\:mm}";

        // Methods demonstrating high cohesion - event-specific operations
        public bool HasAvailableSeats(int requestedSeats)
        {
            return AvailableSeats >= requestedSeats;
        }

        public void BookSeats(int numberOfSeats)
        {
            if (HasAvailableSeats(numberOfSeats))
            {
                AvailableSeats -= numberOfSeats;
            }
            else
            {
                throw new InvalidOperationException("Not enough seats available");
            }
        }

        public void ReleaseSeats(int numberOfSeats)
        {
            AvailableSeats = Math.Min(AvailableSeats + numberOfSeats, TotalSeats);
        }
    }
}
