using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Ticket model - demonstrates ENCAPSULATION and high cohesion
    /// Represents a customer's ticket booking and related data
    /// </summary>
    public class Ticket
    {
        [Key]
        public int TicketId { get; set; }

        public int EventId { get; set; }

        public int CustomerId { get; set; }

        [Required]
        [StringLength(100)]
        public string TicketNumber { get; set; } = string.Empty; // Unique ticket number

        [Required]
        public int Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public int? DiscountId { get; set; }

        public decimal DiscountAmount { get; set; } = 0;

        public decimal FinalPrice { get; set; }

        [StringLength(500)]
        public string? QRCodePath { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled

        public bool IsUsed { get; set; } = false;

        public DateTime? UsedDate { get; set; }

        /// <summary>
        /// Calculates TotalPrice and FinalPrice for this ticket using UnitPrice, Quantity and DiscountAmount.
        /// This method encapsulates the logic so other parts of the system can call it reliably.
        /// </summary>
        public void CalculateFinalPrice()
        {
            TotalPrice = UnitPrice * Quantity;
            FinalPrice = TotalPrice - DiscountAmount;
        }

        /// <summary>
        /// Generates a unique ticket number using the current timestamp and a random suffix.
        /// This is used when creating a new ticket record to provide a human-readable identifier.
        /// </summary>
        /// <returns>New unique ticket number string</returns>
        public static string GenerateTicketNumber()
        {
            return $"STAR{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
        }
    }
}
