using System.ComponentModel.DataAnnotations;
using StarEvents_Pvt_Ltd.Models;

namespace StarEvents_Pvt_Ltd.ViewModels
{
    /// <summary>
    /// Ticket Booking ViewModel
    /// </summary>
    public class BookingViewModel
    {
        public Event Event { get; set; } = new Event();

        [Required(ErrorMessage = "Number of tickets is required")]
        [Range(1, 50, ErrorMessage = "You can book between 1 and 50 tickets")]
        public int Quantity { get; set; } = 1;

        public string? DiscountCode { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalPrice { get; set; }
    }

    /// <summary>
    /// Payment ViewModel
    /// </summary>
    public class PaymentViewModel
    {
        public int TicketId { get; set; }
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        public string PaymentMethod { get; set; } = string.Empty;

        // Credit Card fields
        [Required(ErrorMessage = "Card number is required")]
        [StringLength(19, MinimumLength = 13)]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "CVV is required")]
        [StringLength(4, MinimumLength = 3)]
        public string CVV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiry date is required")]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Card holder name is required")]
        public string CardHolderName { get; set; } = string.Empty;
    }

    /// <summary>
    /// My Tickets ViewModel
    /// </summary>
    public class MyTicketsViewModel
    {
        public List<TicketDetails> Tickets { get; set; } = new List<TicketDetails>();
    }

    public class TicketDetails
    {
        public Ticket Ticket { get; set; } = new Ticket();
        public Event Event { get; set; } = new Event();
        public Payment? Payment { get; set; }
    }
}
