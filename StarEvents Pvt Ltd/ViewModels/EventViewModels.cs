using System.ComponentModel.DataAnnotations;
using StarEvents_Pvt_Ltd.Models;

namespace StarEvents_Pvt_Ltd.ViewModels
{
    /// <summary>
    /// Event List ViewModel
    /// </summary>
    public class EventListViewModel
    {
        public List<Event> Events { get; set; } = new List<Event>();
        public string? SearchTerm { get; set; }
        public string? Category { get; set; }
        public string? City { get; set; }
        public DateTime? EventDate { get; set; }
        public List<string> Categories { get; set; } = new List<string>();
        public List<string> Cities { get; set; } = new List<string>();
    }

    /// <summary>
    /// Event Details ViewModel
    /// </summary>
    public class EventDetailsViewModel
    {
        public Event Event { get; set; } = new Event();
        public string OrganizerName { get; set; } = string.Empty;
        public int AvailableDiscounts { get; set; }
    }

    /// <summary>
    /// Create/Edit Event ViewModel
    /// </summary>
    public class EventFormViewModel
    {
        public int EventId { get; set; }

        [Required(ErrorMessage = "Event name is required")]
        [StringLength(200)]
        public string EventName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required")]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Event time is required")]
        [DataType(DataType.Time)]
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
        [Range(1, 100000)]
        public int TotalSeats { get; set; }

        [Required(ErrorMessage = "Ticket price is required")]
        [Range(0, 1000000)]
        public decimal TicketPrice { get; set; }

        public string? ImageUrl { get; set; }
    }
}
