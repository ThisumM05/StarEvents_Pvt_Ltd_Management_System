// File: User.cs
// Description: Base user model used by Admin, Organizer and Customer types. Encapsulates common user properties and behavior.

using System.ComponentModel.DataAnnotations;

namespace StarEvents_Pvt_Ltd.Models
{
    /// <summary>
    /// Base User class demonstrating INHERITANCE and ENCAPSULATION
    /// All user types (Admin, Organizer, Customer) inherit from this class
    /// </summary>
    public abstract class User
    {
        // Encapsulation: Private fields with public properties (getters/setters)
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        [StringLength(20)]
        public string UserType { get; set; } = string.Empty; // Admin, Organizer, Customer

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Computed property returning the user's full name.
        /// Combines FirstName and LastName for display purposes.
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// Virtual method that returns a textual description of the user's role.
        /// Derived classes override this to provide more specific role text.
        /// </summary>
        /// <returns>String representing the user role</returns>
        public virtual string GetUserRole()
        {
            // Default implementation simply returns the UserType string
            return UserType;
        }
    }
}
