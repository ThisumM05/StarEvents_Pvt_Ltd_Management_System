// File: Payment.cs
// Description: Payment model recording transactions for ticket payments.

using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Payment model - demonstrates ENCAPSULATION
    /// Represents a payment record associated with a ticket booking
    /// </summary>
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public int TicketId { get; set; }

        public int CustomerId { get; set; }

        [Required]
        [StringLength(100)]
        public string TransactionId { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = string.Empty; // CreditCard, DebitCard, PayPal, etc.

        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Refunded

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Remarks { get; set; }

        /// <summary>
        /// Generates a unique transaction id based on timestamp and a random number.
        /// Useful for mapping payments to external gateway responses.
        /// </summary>
        /// <returns>Unique transaction id string</returns>
        public static string GenerateTransactionId()
        {
            return $"TXN{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(10000, 99999)}";
        }
    }
}
