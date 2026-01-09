using Microsoft.AspNetCore.Mvc;
using StarEvents_Pvt_Ltd.Data;
using StarEvents_Pvt_Ltd.Models;
using StarEvents_Pvt_Ltd.ViewModels;
using StarEvents_Pvt_Ltd.Interfaces;

namespace StarEvents_Pvt_Ltd.Controllers
{
    /// <summary>
    /// Organizer Controller - handles event management for organizers
    /// Demonstrates HIGH COHESION - only handles organizer operations
    /// </summary>
    public class OrganizerController : Controller
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly IReportService _reportService;

        public OrganizerController(DatabaseHelper dbHelper, IReportService reportService)
        {
            _dbHelper = dbHelper;
            _reportService = reportService;
        }

        // GET: Organizer/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Organizer")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Get organizer statistics
                string statsQuery = @"
                    SELECT 
                        COUNT(DISTINCT e.EventId) as TotalEvents,
                        COUNT(DISTINCT t.TicketId) as TotalTicketsSold,
                        COALESCE(SUM(t.FinalPrice), 0) as TotalRevenue,
                        COUNT(DISTINCT CASE WHEN e.IsActive = 1 THEN e.EventId END) as ActiveEvents
                    FROM Events e
                    LEFT JOIN Tickets t ON e.EventId = t.EventId AND t.Status = 'Confirmed'
                    WHERE e.OrganizerId = @OrganizerId";

                var parameters = new Dictionary<string, object> { { "@OrganizerId", userId.Value } };
                var statsResults = await _dbHelper.ExecuteReaderAsync(statsQuery, parameters);

                if (statsResults.Count > 0)
                {
                    ViewBag.Stats = statsResults[0];
                }

                // Get recent events
                string eventsQuery = @"
                    SELECT e.*, 
                           COUNT(DISTINCT t.TicketId) as TicketsSold,
                           COALESCE(SUM(t.FinalPrice), 0) as Revenue
                    FROM Events e
                    LEFT JOIN Tickets t ON e.EventId = t.EventId AND t.Status = 'Confirmed'
                    WHERE e.OrganizerId = @OrganizerId
                    GROUP BY e.EventId
                    ORDER BY e.CreatedAt DESC
                    LIMIT 10";

                var eventsResults = await _dbHelper.ExecuteReaderAsync(eventsQuery, parameters);
                ViewBag.RecentEvents = eventsResults;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Organizer/MyEvents
        public async Task<IActionResult> MyEvents()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = @"
                    SELECT e.*, 
                           (e.TotalSeats - e.AvailableSeats) as SoldSeats,
                           COUNT(DISTINCT t.TicketId) as TotalTickets,
                           COALESCE(SUM(t.FinalPrice), 0) as Revenue
                    FROM Events e
                    LEFT JOIN Tickets t ON e.EventId = t.EventId AND t.Status = 'Confirmed'
                    WHERE e.OrganizerId = @OrganizerId
                    GROUP BY e.EventId
                    ORDER BY e.EventDate DESC";

                var parameters = new Dictionary<string, object> { { "@OrganizerId", userId.Value } };
                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                ViewBag.Events = results;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Organizer/CreateEvent
        public IActionResult CreateEvent()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // POST: Organizer/CreateEvent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(EventFormViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                string query = @"
                    INSERT INTO Events (EventName, Description, Category, EventDate, EventTime, Location, 
                                       City, Venue, TotalSeats, AvailableSeats, TicketPrice, ImageUrl, 
                                       OrganizerId, CreatedAt, IsActive)
                    VALUES (@EventName, @Description, @Category, @EventDate, @EventTime, @Location,
                           @City, @Venue, @TotalSeats, @AvailableSeats, @TicketPrice, @ImageUrl,
                           @OrganizerId, @CreatedAt, 1)";

                var parameters = new Dictionary<string, object>
                {
                    { "@EventName", model.EventName },
                    { "@Description", model.Description },
                    { "@Category", model.Category },
                    { "@EventDate", model.EventDate },
                    { "@EventTime", model.EventTime },
                    { "@Location", model.Location },
                    { "@City", model.City },
                    { "@Venue", model.Venue },
                    { "@TotalSeats", model.TotalSeats },
                    { "@AvailableSeats", model.TotalSeats }, // Initially all seats available
                    { "@TicketPrice", model.TicketPrice },
                    { "@ImageUrl", model.ImageUrl ?? "" },
                    { "@OrganizerId", userId.Value },
                    { "@CreatedAt", DateTime.Now }
                };

                await _dbHelper.ExecuteNonQueryAsync(query, parameters);

                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction("MyEvents");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View(model);
            }
        }

        // GET: Organizer/EditEvent/5
        public async Task<IActionResult> EditEvent(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "SELECT * FROM Events WHERE EventId = @EventId AND OrganizerId = @OrganizerId";
                var parameters = new Dictionary<string, object>
                {
                    { "@EventId", id },
                    { "@OrganizerId", userId.Value }
                };

                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                if (results.Count == 0)
                {
                    return NotFound();
                }

                var row = results[0];
                var model = new EventFormViewModel
                {
                    EventId = Convert.ToInt32(row["EventId"]),
                    EventName = row["EventName"].ToString() ?? "",
                    Description = row["Description"].ToString() ?? "",
                    Category = row["Category"].ToString() ?? "",
                    EventDate = Convert.ToDateTime(row["EventDate"]),
                    EventTime = (TimeSpan)row["EventTime"],
                    Location = row["Location"].ToString() ?? "",
                    City = row["City"].ToString() ?? "",
                    Venue = row["Venue"].ToString() ?? "",
                    TotalSeats = Convert.ToInt32(row["TotalSeats"]),
                    TicketPrice = Convert.ToDecimal(row["TicketPrice"]),
                    ImageUrl = row["ImageUrl"]?.ToString()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // POST: Organizer/EditEvent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(EventFormViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                string query = @"
                    UPDATE Events 
                    SET EventName = @EventName, Description = @Description, Category = @Category,
                        EventDate = @EventDate, EventTime = @EventTime, Location = @Location,
                        City = @City, Venue = @Venue, TicketPrice = @TicketPrice, ImageUrl = @ImageUrl
                    WHERE EventId = @EventId AND OrganizerId = @OrganizerId";

                var parameters = new Dictionary<string, object>
                {
                    { "@EventId", model.EventId },
                    { "@EventName", model.EventName },
                    { "@Description", model.Description },
                    { "@Category", model.Category },
                    { "@EventDate", model.EventDate },
                    { "@EventTime", model.EventTime },
                    { "@Location", model.Location },
                    { "@City", model.City },
                    { "@Venue", model.Venue },
                    { "@TicketPrice", model.TicketPrice },
                    { "@ImageUrl", model.ImageUrl ?? "" },
                    { "@OrganizerId", userId.Value }
                };

                await _dbHelper.ExecuteNonQueryAsync(query, parameters);

                TempData["SuccessMessage"] = "Event updated successfully!";
                return RedirectToAction("MyEvents");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View(model);
            }
        }

        // GET: Organizer/EventReport/5
        public async Task<IActionResult> EventReport(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Get event details
                string eventQuery = "SELECT * FROM Events WHERE EventId = @EventId AND OrganizerId = @OrganizerId";
                var eventParams = new Dictionary<string, object>
                {
                    { "@EventId", id },
                    { "@OrganizerId", userId.Value }
                };
                var eventResults = await _dbHelper.ExecuteReaderAsync(eventQuery, eventParams);

                if (eventResults.Count == 0)
                {
                    return Forbid();
                }

                var eventData = eventResults[0];

                // Get bookings for this event
                string bookingsQuery = @"
                    SELECT t.*, u.FirstName, u.LastName,
                           CONCAT(u.FirstName, ' ', u.LastName) as CustomerName
                    FROM Tickets t
                    JOIN Users u ON t.CustomerId = u.UserId
                    WHERE t.EventId = @EventId
                    ORDER BY t.BookingDate DESC";

                var bookingsResults = await _dbHelper.ExecuteReaderAsync(bookingsQuery, 
                    new Dictionary<string, object> { { "@EventId", id } });

                // Create report dictionary
                var report = new Dictionary<string, object>(eventData)
                {
                    ["Bookings"] = bookingsResults
                };

                ViewBag.Report = report;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Organizer/RevenueReport
        public async Task<IActionResult> RevenueReport(DateTime? startDate, DateTime? endDate)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Default to current month if no dates provided
            if (!startDate.HasValue)
            {
                startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
            if (!endDate.HasValue)
            {
                endDate = DateTime.Now;
            }

            try
            {
                // Get overall statistics
                string statsQuery = @"
                    SELECT 
                        COUNT(DISTINCT e.EventId) as TotalEvents,
                        COUNT(DISTINCT t.TicketId) as TotalTicketsSold,
                        COALESCE(SUM(t.FinalPrice), 0) as TotalRevenue
                    FROM Events e
                    LEFT JOIN Tickets t ON e.EventId = t.EventId AND t.Status = 'Confirmed'
                    WHERE e.OrganizerId = @OrganizerId
                    AND t.BookingDate BETWEEN @StartDate AND @EndDate";

                var statsParams = new Dictionary<string, object>
                {
                    { "@OrganizerId", userId.Value },
                    { "@StartDate", startDate.Value },
                    { "@EndDate", endDate.Value }
                };

                var statsResults = await _dbHelper.ExecuteReaderAsync(statsQuery, statsParams);
                
                var report = new Dictionary<string, object>();
                
                if (statsResults.Count > 0)
                {
                    report["TotalEvents"] = statsResults[0]["TotalEvents"];
                    report["TotalTicketsSold"] = statsResults[0]["TotalTicketsSold"];
                    report["TotalRevenue"] = statsResults[0]["TotalRevenue"];
                }
                else
                {
                    report["TotalEvents"] = 0;
                    report["TotalTicketsSold"] = 0;
                    report["TotalRevenue"] = 0m;
                }

                // Get revenue by event
                string eventRevenueQuery = @"
                    SELECT 
                        e.EventId,
                        e.EventName,
                        e.Category,
                        e.EventDate,
                        e.IsActive,
                        COUNT(DISTINCT t.TicketId) as TicketsSold,
                        COALESCE(SUM(t.FinalPrice), 0) as Revenue
                    FROM Events e
                    LEFT JOIN Tickets t ON e.EventId = t.EventId AND t.Status = 'Confirmed'
                    WHERE e.OrganizerId = @OrganizerId
                    AND (t.BookingDate BETWEEN @StartDate AND @EndDate OR t.BookingDate IS NULL)
                    GROUP BY e.EventId, e.EventName, e.Category, e.EventDate, e.IsActive
                    ORDER BY Revenue DESC";

                var eventRevenueResults = await _dbHelper.ExecuteReaderAsync(eventRevenueQuery, statsParams);
                report["EventRevenues"] = eventRevenueResults;

                // Get monthly breakdown
                string monthlyQuery = @"
                    SELECT 
                        DATE_FORMAT(t.BookingDate, '%Y-%m') as Month,
                        COUNT(DISTINCT e.EventId) as EventCount,
                        COUNT(t.TicketId) as TicketsSold,
                        COALESCE(SUM(t.FinalPrice), 0) as Revenue
                    FROM Tickets t
                    JOIN Events e ON t.EventId = e.EventId
                    WHERE e.OrganizerId = @OrganizerId
                    AND t.BookingDate BETWEEN @StartDate AND @EndDate
                    AND t.Status = 'Confirmed'
                    GROUP BY DATE_FORMAT(t.BookingDate, '%Y-%m')
                    ORDER BY Month";

                var monthlyResults = await _dbHelper.ExecuteReaderAsync(monthlyQuery, statsParams);
                report["MonthlyRevenue"] = monthlyResults;

                ViewBag.Report = report;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // NEW: GET: Organizer/ActivateEvent/5
        public async Task<IActionResult> ActivateEvent(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Organizer")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Only activate events owned by this organizer
                string query = "UPDATE Events SET IsActive = 1 WHERE EventId = @EventId AND OrganizerId = @OrganizerId";
                var parameters = new Dictionary<string, object>
                {
                    { "@EventId", id },
                    { "@OrganizerId", userId.Value }
                };

                var affected = await _dbHelper.ExecuteNonQueryAsync(query, parameters);

                if (affected > 0)
                {
                    TempData["SuccessMessage"] = "Event activated successfully!";
                }
                else
                {
                    TempData["Error"] = "Unable to activate event. You may not own this event or it does not exist.";
                }

                return RedirectToAction("MyEvents");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("MyEvents");
            }
        }

        // NEW: GET: Organizer/DeactivateEvent/5
        public async Task<IActionResult> DeactivateEvent(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Organizer")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Only deactivate events owned by this organizer
                string query = "UPDATE Events SET IsActive = 0 WHERE EventId = @EventId AND OrganizerId = @OrganizerId";
                var parameters = new Dictionary<string, object>
                {
                    { "@EventId", id },
                    { "@OrganizerId", userId.Value }
                };

                var affected = await _dbHelper.ExecuteNonQueryAsync(query, parameters);

                if (affected > 0)
                {
                    TempData["SuccessMessage"] = "Event deactivated successfully!";
                }
                else
                {
                    TempData["Error"] = "Unable to deactivate event. You may not own this event or it does not exist.";
                }

                return RedirectToAction("MyEvents");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("MyEvents");
            }
        }
    }
}
