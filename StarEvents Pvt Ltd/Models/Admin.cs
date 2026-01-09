// File: Admin.cs
// Description: Admin model extending User for administrator-specific properties and behavior.

using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Admin class - demonstrates INHERITANCE
    /// Inherits from base User class
    /// Represents system administrators with optional department and last login tracking
    /// </summary>
    public class Admin : User
    {
        [StringLength(100)]
        public string? Department { get; set; }

        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Constructor sets the UserType to Admin to identify this user type in the system.
        /// </summary>
        public Admin()
        {
            UserType = "Admin";
        }

        /// <summary>
        /// Returns a human-friendly administrator role string for display/logging.
        /// </summary>
        public override string GetUserRole()
        {
            return $"Administrator - {Department ?? "General"}";
        }
    }
}
