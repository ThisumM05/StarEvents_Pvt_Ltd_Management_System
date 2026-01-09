using MySql.Data.MySqlClient;
using StarEvents_Pvt_Ltd.Interfaces;

namespace StarEvents_Pvt_Ltd.Services
{
    /// <summary>
    /// Report Service Implementation
    /// Demonstrates ABSTRACTION - implements IReportService interface
    /// High cohesion - only handles reporting operations
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly string _connectionString;

        public ReportService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        /// <summary>
        /// GenerateSalesReport: Aggregates ticket sales and revenue between startDate and endDate.
        /// Controllers (Admin) call this to display sales summaries and event-wise breakdowns.
        /// </summary>
        public async Task<SalesReport> GenerateSalesReport(DateTime startDate, DateTime endDate)
        {
            var report = new SalesReport
            {
                StartDate = startDate,
                EndDate = endDate
            };

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Get total revenue and tickets sold
                string query = @"
                    SELECT 
                        COUNT(DISTINCT t.TicketId) as TotalTickets,
                        SUM(t.FinalPrice) as TotalRevenue,
                        COUNT(DISTINCT t.EventId) as TotalEvents
                    FROM Tickets t
                    WHERE t.BookingDate BETWEEN @StartDate AND @EndDate
                    AND t.Status = 'Confirmed'";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            report.TotalTicketsSold = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                            report.TotalRevenue = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1);
                            report.TotalEvents = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                        }
                    }
                }

                // Get event-wise sales breakdown
                string eventQuery = @"
                    SELECT 
                        e.EventId,
                        e.EventName,
                        COUNT(t.TicketId) as TicketsSold,
                        SUM(t.FinalPrice) as Revenue
                    FROM Events e
                    LEFT JOIN Tickets t ON e.EventId = t.EventId
                    WHERE t.BookingDate BETWEEN @StartDate AND @EndDate
                    AND t.Status = 'Confirmed'
                    GROUP BY e.EventId, e.EventName
                    ORDER BY Revenue DESC";

                using (var cmd = new MySqlCommand(eventQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            report.EventSales.Add(new EventSalesData
                            {
                                EventId = reader.GetInt32(0),
                                EventName = reader.GetString(1),
                                TicketsSold = reader.GetInt32(2),
                                Revenue = reader.GetDecimal(3)
                            });
                        }
                    }
                }
            }

            return report;
        }

        /// <summary>
        /// GenerateEventReport: Provides performance metrics for a single event, such as sold seats and revenue.
        /// Used by organizers or admin when viewing event-specific analytics.
        /// </summary>
        public async Task<EventPerformanceReport> GenerateEventReport(int eventId)
        {
            var report = new EventPerformanceReport();

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT 
                        e.EventId,
                        e.EventName,
                        e.TotalSeats,
                        e.AvailableSeats,
                        (e.TotalSeats - e.AvailableSeats) as SoldSeats,
                        COALESCE(SUM(t.FinalPrice), 0) as TotalRevenue
                    FROM Events e
                    LEFT JOIN Tickets t ON e.EventId = t.EventId AND t.Status = 'Confirmed'
                    WHERE e.EventId = @EventId
                    GROUP BY e.EventId, e.EventName, e.TotalSeats, e.AvailableSeats";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@EventId", eventId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            report.EventId = reader.GetInt32(0);
                            report.EventName = reader.GetString(1);
                            report.TotalSeats = reader.GetInt32(2);
                            report.AvailableSeats = reader.GetInt32(3);
                            report.SoldSeats = reader.GetInt32(4);
                            report.TotalRevenue = reader.GetDecimal(5);
                            report.OccupancyRate = report.TotalSeats > 0 
                                ? (decimal)report.SoldSeats / report.TotalSeats * 100 
                                : 0;
                        }
                    }
                }
            }

            return report;
        }

        /// <summary>
        /// GenerateOrganizerReport: Summarizes revenue and ticketing stats for a specific organizer over a date range.
        /// This is called by OrganizerController to build revenue dashboards.
        /// </summary>
        public async Task<OrganizerRevenueReport> GenerateOrganizerReport(int organizerId, DateTime startDate, DateTime endDate)
        {
            var report = new OrganizerRevenueReport
            {
                OrganizerId = organizerId,
                StartDate = startDate,
                EndDate = endDate
            };

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Get organizer details and summary
                string summaryQuery = @"
                    SELECT 
                        u.FirstName,
                        u.LastName,
                        COUNT(DISTINCT e.EventId) as TotalEvents,
                        COUNT(DISTINCT t.TicketId) as TotalTickets,
                        COALESCE(SUM(t.FinalPrice), 0) as TotalRevenue
                    FROM Users u
                    LEFT JOIN Events e ON u.UserId = e.OrganizerId
                    LEFT JOIN Tickets t ON e.EventId = t.EventId AND t.Status = 'Confirmed'
                    WHERE u.UserId = @OrganizerId
                    AND t.BookingDate BETWEEN @StartDate AND @EndDate
                    GROUP BY u.FirstName, u.LastName";

                using (var cmd = new MySqlCommand(summaryQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@OrganizerId", organizerId);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            report.OrganizerName = $"{reader.GetString(0)} {reader.GetString(1)}";
                            report.TotalEvents = reader.GetInt32(2);
                            report.TotalTicketsSold = reader.GetInt32(3);
                            report.TotalRevenue = reader.GetDecimal(4);
                        }
                    }
                }
            }

            return report;
        }

        /// <summary>
        /// GenerateCustomerReport: Produces a summary of customer activity (bookings, total spent, loyalty points).
        /// Useful for customer service and user-facing account pages.
        /// </summary>
        public async Task<CustomerActivityReport> GenerateCustomerReport(int customerId)
        {
            var report = new CustomerActivityReport { CustomerId = customerId };

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT 
                        u.FirstName,
                        u.LastName,
                        COUNT(t.TicketId) as TotalBookings,
                        COALESCE(SUM(t.FinalPrice), 0) as TotalSpent,
                        c.LoyaltyPoints
                    FROM Users u
                    LEFT JOIN Customers c ON u.UserId = c.UserId
                    LEFT JOIN Tickets t ON u.UserId = t.CustomerId
                    WHERE u.UserId = @CustomerId
                    GROUP BY u.FirstName, u.LastName, c.LoyaltyPoints";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            report.CustomerName = $"{reader.GetString(0)} {reader.GetString(1)}";
                            report.TotalBookings = reader.GetInt32(2);
                            report.TotalSpent = reader.GetDecimal(3);
                            report.LoyaltyPoints = reader.IsDBNull(4) ? 0 : reader.GetInt32(4);
                        }
                    }
                }
            }

            return report;
        }

        /// <summary>
        /// GenerateSystemStats: Aggregates high-level system statistics for the admin dashboard.
        /// Counts users, events and revenue metrics used in AdminController.Dashboard.
        /// </summary>
        public async Task<SystemStatistics> GenerateSystemStats()
        {
            var stats = new SystemStatistics();

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Get user statistics
                string userQuery = @"
                    SELECT 
                        COUNT(*) as TotalUsers,
                        SUM(CASE WHEN UserType = 'Customer' THEN 1 ELSE 0 END) as TotalCustomers,
                        SUM(CASE WHEN UserType = 'Organizer' THEN 1 ELSE 0 END) as TotalOrganizers
                    FROM Users";

                using (var cmd = new MySqlCommand(userQuery, connection))
                {
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            stats.TotalUsers = reader.GetInt32(0);
                            stats.TotalCustomers = Convert.ToInt32(reader.GetInt64(1));
                            stats.TotalOrganizers = Convert.ToInt32(reader.GetInt64(2));
                        }
                    }
                }

                // Get event statistics
                string eventQuery = @"
                    SELECT 
                        COUNT(*) as TotalEvents,
                        SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) as ActiveEvents
                    FROM Events";

                using (var cmd = new MySqlCommand(eventQuery, connection))
                {
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            stats.TotalEvents = reader.GetInt32(0);
                            stats.ActiveEvents = Convert.ToInt32(reader.GetInt64(1));
                        }
                    }
                }

                // Get revenue statistics
                string revenueQuery = @"
                    SELECT 
                        COUNT(*) as TotalTickets,
                        COALESCE(SUM(FinalPrice), 0) as TotalRevenue,
                        COALESCE(SUM(CASE WHEN MONTH(BookingDate) = MONTH(CURDATE()) AND YEAR(BookingDate) = YEAR(CURDATE()) THEN FinalPrice ELSE 0 END), 0) as RevenueThisMonth,
                        COALESCE(SUM(CASE WHEN YEAR(BookingDate) = YEAR(CURDATE()) THEN FinalPrice ELSE 0 END), 0) as RevenueThisYear
                    FROM Tickets
                    WHERE Status = 'Confirmed'";

                using (var cmd = new MySqlCommand(revenueQuery, connection))
                {
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            stats.TotalTicketsSold = reader.GetInt32(0);
                            stats.TotalRevenue = reader.GetDecimal(1);
                            stats.RevenueThisMonth = reader.GetDecimal(2);
                            stats.RevenueThisYear = reader.GetDecimal(3);
                        }
                    }
                }
            }

            return stats;
        }
    }
}
