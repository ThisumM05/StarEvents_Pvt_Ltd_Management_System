using StarEvents_Pvt_Ltd.Models;

namespace StarEvents_Pvt_Ltd.Interfaces
{
    /// <summary>
    /// Report Service Interface - demonstrates ABSTRACTION
    /// Different report implementations can be created
    /// Promotes LOOSE COUPLING
    /// </summary>
    public interface IReportService
    {
        /// <summary>
        /// Generates system-wide statistics used on the Admin dashboard (user counts, event counts, etc.).
        /// Returns a strongly-typed SystemStatistics model.
        /// </summary>
        Task<SystemStatistics> GenerateSystemStats();

        /// <summary>
        /// Generates a sales report for the given date range for admin use.
        /// Returns a SalesReport view model summarizing sales, revenue and other metrics.
        /// </summary>
        Task<SalesReport> GenerateSalesReport(DateTime startDate, DateTime endDate);

        /// <summary>
        /// Generates an event performance report for a single event.
        /// </summary>
        Task<EventPerformanceReport> GenerateEventReport(int eventId);

        /// <summary>
        /// Generates revenue report for an organizer over a date range (used by Organizer controller).
        /// </summary>
        Task<OrganizerRevenueReport> GenerateOrganizerReport(int organizerId, DateTime startDate, DateTime endDate);

        /// <summary>
        /// Generates a customer activity report summarizing bookings and spending for a customer.
        /// </summary>
        Task<CustomerActivityReport> GenerateCustomerReport(int customerId);
    }

    // Report Models
    public class SalesReport
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public int TotalEvents { get; set; }
        public List<EventSalesData> EventSales { get; set; } = new List<EventSalesData>();
    }

    public class EventSalesData
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class EventPerformanceReport
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public int SoldSeats { get; set; }
        public int AvailableSeats { get; set; }
        public decimal OccupancyRate { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class OrganizerRevenueReport
    {
        public int OrganizerId { get; set; }
        public string OrganizerName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public List<EventSalesData> EventBreakdown { get; set; } = new List<EventSalesData>();
    }

    public class CustomerActivityReport
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int TotalBookings { get; set; }
        public decimal TotalSpent { get; set; }
        public int LoyaltyPoints { get; set; }
        public List<string> FavoriteCategories { get; set; } = new List<string>();
    }

    public class SystemStatistics
    {
        public int TotalUsers { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrganizers { get; set; }
        public int TotalEvents { get; set; }
        public int ActiveEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal RevenueThisYear { get; set; }
    }
}
