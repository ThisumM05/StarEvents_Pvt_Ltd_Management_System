// File: Organizer.cs
// Description: Organizer model extending User with organizer-specific properties and behavior.

using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Organizer class - demonstrates INHERITANCE
    /// Inherits from base User class
    /// Represents event organizers and their specific attributes
    /// </summary>
    public class Organizer : User
    {
        [StringLength(100)]
        public string? CompanyName { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        public bool IsVerified { get; set; } = false;

        public decimal TotalRevenue { get; set; } = 0;

        /// <summary>
        /// Constructor sets the UserType to Organizer so the system recognizes this user variant.
        /// </summary>
        public Organizer()
        {
            UserType = "Organizer";
        }

        /// <summary>
        /// Overrides base class to return a human-readable organizer role.
        /// Useful when displaying user role in UI or logs.
        /// </summary>
        public override string GetUserRole()
        {
            return $"Event Organizer - {CompanyName ?? "Independent"}";
        }

        /// <summary>
        /// Updates the total revenue for the organizer. This method is used when booking payments
        /// are finalized and revenue needs to be added to the organizer's account.
        /// </summary>
        /// <param name="amount">Amount to add to organizer revenue</param>
        public void UpdateRevenue(decimal amount)
        {
            TotalRevenue += amount;
        }
    }
}
