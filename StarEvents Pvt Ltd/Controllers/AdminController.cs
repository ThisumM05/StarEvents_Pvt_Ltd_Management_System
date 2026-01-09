// File: AdminController.cs
// Description: Controller for administrative operations (managing users, events, discounts, reports).
// Only accessible to Admin users; contains actions for dashboard, user/event management and reports.

using Microsoft.AspNetCore.Mvc;
using StarEvents_Pvt_Ltd.Data;
using StarEvents_Pvt_Ltd.Interfaces;
using StarEvents_Pvt_Ltd.Models;

namespace StarEvents_Pvt_Ltd.Controllers
{
    /// <summary>
    /// Admin Controller - handles administrative operations
    /// Demonstrates HIGH COHESION - only handles admin operations
    /// </summary>
    public class AdminController : Controller
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly IReportService _reportService;

        public AdminController(DatabaseHelper dbHelper, IReportService reportService)
        {
            _dbHelper = dbHelper;
            _reportService = reportService;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Get system statistics using IReportService (ABSTRACTION)
                var stats = await _reportService.GenerateSystemStats();
                return View(stats);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users(string? userType)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var currentUserType = HttpContext.Session.GetString("UserType");

            if (userId == null || currentUserType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "SELECT * FROM Users WHERE 1=1";
                Dictionary<string, object>? parameters = null;

                if (!string.IsNullOrWhiteSpace(userType))
                {
                    query += " AND UserType = @UserType";
                    parameters = new Dictionary<string, object> { { "@UserType", userType } };
                }

                query += " ORDER BY CreatedAt DESC";

                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);
                ViewBag.Users = results;
                ViewBag.SelectedUserType = userType;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // POST: Admin/ToggleUserStatus
        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(int userId)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (currentUserId == null || userType != "Admin")
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                string query = @"
                    UPDATE Users 
                    SET IsActive = NOT IsActive 
                    WHERE UserId = @UserId";

                var parameters = new Dictionary<string, object> { { "@UserId", userId } };
                await _dbHelper.ExecuteNonQueryAsync(query, parameters);

                return Json(new { success = true, message = "User status updated" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/Events
        public async Task<IActionResult> Events(string? status)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = @"
                    SELECT e.*, CONCAT(u.FirstName, ' ', u.LastName) as OrganizerName,
                           (e.TotalSeats - e.AvailableSeats) as SoldSeats
                    FROM Events e
                    INNER JOIN Users u ON e.OrganizerId = u.UserId
                    WHERE 1=1";

                Dictionary<string, object>? parameters = null;

                if (status == "active")
                {
                    query += " AND e.IsActive = 1";
                }
                else if (status == "inactive")
                {
                    query += " AND e.IsActive = 0";
                }

                query += " ORDER BY e.CreatedAt DESC";

                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);
                ViewBag.Events = results;
                ViewBag.SelectedStatus = status;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // POST: Admin/ToggleEventStatus
        [HttpPost]
        public async Task<IActionResult> ToggleEventStatus(int eventId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                string query = @"
                    UPDATE Events 
                    SET IsActive = NOT IsActive 
                    WHERE EventId = @EventId";

                var parameters = new Dictionary<string, object> { { "@EventId", eventId } };
                await _dbHelper.ExecuteNonQueryAsync(query, parameters);

                return Json(new { success = true, message = "Event status updated" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Admin/Bookings
        public async Task<IActionResult> Bookings()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = @"
                    SELECT t.*, e.EventName, 
                           CONCAT(u.FirstName, ' ', u.LastName) as CustomerName,
                           p.TransactionId, p.Status as PaymentStatus
                    FROM Tickets t
                    INNER JOIN Events e ON t.EventId = e.EventId
                    INNER JOIN Users u ON t.CustomerId = u.UserId
                    LEFT JOIN Payments p ON t.TicketId = p.TicketId
                    ORDER BY t.BookingDate DESC
                    LIMIT 100";

                var results = await _dbHelper.ExecuteReaderAsync(query);
                ViewBag.Bookings = results;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Admin/Discounts
        public async Task<IActionResult> Discounts()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "SELECT * FROM Discounts ORDER BY CreatedAt DESC";
                var results = await _dbHelper.ExecuteReaderAsync(query);
                ViewBag.Discounts = results;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Admin/CreateDiscount
        public IActionResult CreateDiscount()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // POST: Admin/CreateDiscount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDiscount(Discount model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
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
                    INSERT INTO Discounts (DiscountCode, Description, DiscountType, DiscountValue, 
                                          MinimumPurchase, MaximumDiscount, ValidFrom, ValidTo, 
                                          UsageLimit, UsedCount, IsActive, CreatedAt)
                    VALUES (@DiscountCode, @Description, @DiscountType, @DiscountValue,
                           @MinimumPurchase, @MaximumDiscount, @ValidFrom, @ValidTo,
                           @UsageLimit, 0, @IsActive, @CreatedAt)";

                var parameters = new Dictionary<string, object>
                {
                    { "@DiscountCode", model.DiscountCode },
                    { "@Description", model.Description },
                    { "@DiscountType", model.DiscountType },
                    { "@DiscountValue", model.DiscountValue },
                    { "@MinimumPurchase", model.MinimumPurchase ?? (object)DBNull.Value },
                    { "@MaximumDiscount", model.MaximumDiscount ?? (object)DBNull.Value },
                    { "@ValidFrom", model.ValidFrom },
                    { "@ValidTo", model.ValidTo },
                    { "@UsageLimit", model.UsageLimit ?? (object)DBNull.Value },
                    { "@IsActive", model.IsActive },
                    { "@CreatedAt", DateTime.Now }
                };

                await _dbHelper.ExecuteNonQueryAsync(query, parameters);

                TempData["SuccessMessage"] = "Discount created successfully!";
                return RedirectToAction("Discounts");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View(model);
            }
        }

        // GET: Admin/SalesReport
        public async Task<IActionResult> SalesReport(DateTime? startDate, DateTime? endDate)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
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
                // Generate report using IReportService (ABSTRACTION)
                var report = await _reportService.GenerateSalesReport(startDate.Value, endDate.Value);
                ViewBag.StartDate = startDate.Value;
                ViewBag.EndDate = endDate.Value;
                return View(report);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Admin/ActivateEvent/5
        public async Task<IActionResult> ActivateEvent(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "UPDATE Events SET IsActive = 1 WHERE EventId = @EventId";
                await _dbHelper.ExecuteNonQueryAsync(query, new Dictionary<string, object> { { "@EventId", id } });
                
                TempData["SuccessMessage"] = "Event activated successfully!";
                return RedirectToAction("Events");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Events");
            }
        }

        // GET: Admin/DeactivateEvent/5
        public async Task<IActionResult> DeactivateEvent(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "UPDATE Events SET IsActive = 0 WHERE EventId = @EventId";
                await _dbHelper.ExecuteNonQueryAsync(query, new Dictionary<string, object> { { "@EventId", id } });
                
                TempData["SuccessMessage"] = "Event deactivated successfully!";
                return RedirectToAction("Events");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Events");
            }
        }

        // GET: Admin/DeleteEvent/5
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Delete associated tickets first (cascade delete)
                string deleteTicketsQuery = "DELETE FROM Tickets WHERE EventId = @EventId";
                await _dbHelper.ExecuteNonQueryAsync(deleteTicketsQuery, new Dictionary<string, object> { { "@EventId", id } });

                // Delete the event
                string deleteEventQuery = "DELETE FROM Events WHERE EventId = @EventId";
                await _dbHelper.ExecuteNonQueryAsync(deleteEventQuery, new Dictionary<string, object> { { "@EventId", id } });
                
                TempData["SuccessMessage"] = "Event deleted successfully!";
                return RedirectToAction("Events");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Events");
            }
        }

        // GET: Admin/ActivateDiscount/5
        public async Task<IActionResult> ActivateDiscount(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "UPDATE Discounts SET IsActive = 1 WHERE DiscountId = @DiscountId";
                await _dbHelper.ExecuteNonQueryAsync(query, new Dictionary<string, object> { { "@DiscountId", id } });
                
                TempData["SuccessMessage"] = "Discount activated successfully!";
                return RedirectToAction("Discounts");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Discounts");
            }
        }

        // GET: Admin/DeactivateDiscount/5
        public async Task<IActionResult> DeactivateDiscount(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "UPDATE Discounts SET IsActive = 0 WHERE DiscountId = @DiscountId";
                await _dbHelper.ExecuteNonQueryAsync(query, new Dictionary<string, object> { { "@DiscountId", id } });
                
                TempData["SuccessMessage"] = "Discount deactivated successfully!";
                return RedirectToAction("Discounts");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Discounts");
            }
        }

        // GET: Admin/DeleteDiscount/5
        public async Task<IActionResult> DeleteDiscount(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userType = HttpContext.Session.GetString("UserType");

            if (userId == null || userType != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                string query = "DELETE FROM Discounts WHERE DiscountId = @DiscountId";
                await _dbHelper.ExecuteNonQueryAsync(query, new Dictionary<string, object> { { "@DiscountId", id } });
                
                TempData["SuccessMessage"] = "Discount deleted successfully!";
                return RedirectToAction("Discounts");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Discounts");
            }
        }
    }
}
