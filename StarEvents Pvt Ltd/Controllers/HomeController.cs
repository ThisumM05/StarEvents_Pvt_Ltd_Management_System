// File: HomeController.cs
// Description: Controller for public site pages: home, diagnostics, database status and error handling.

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StarEvents_Pvt_Ltd.Data;
using StarEvents_Pvt_Ltd.Models;

namespace StarEvents_Pvt_Ltd.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DatabaseHelper _dbHelper;

        public HomeController(ILogger<HomeController> logger, DatabaseHelper dbHelper)
        {
            _logger = logger;
            _dbHelper = dbHelper;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Get upcoming events from database (events happening today or in the future)
                string query = @"
                    SELECT * FROM Events 
                    WHERE IsActive = 1 AND EventDate >= CURDATE()
                    ORDER BY EventDate ASC 
                    LIMIT 6";

                var results = await _dbHelper.ExecuteReaderAsync(query);
                ViewBag.FeaturedEvents = results;
                
                _logger.LogInformation($"Loaded {results.Count} upcoming events for homepage");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading upcoming events for homepage");
                ViewBag.FeaturedEvents = new List<Dictionary<string, object>>();
                ViewBag.DatabaseError = "Unable to load events. Please check if the database is connected.";
            }

            return View();
        }

        // Database Connection Test Endpoint
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var (success, message) = await _dbHelper.TestConnectionWithDetailsAsync();
                
                if (!success)
                {
                    return Json(new
                    {
                        success = false,
                        message = "? Database Connection Failed",
                        error = message,
                        connectionString = _dbHelper.GetConnectionString(),
                        troubleshooting = new
                        {
                            step1 = "Check XAMPP Control Panel - MySQL should be running (green)",
                            step2 = "Verify database exists in phpMyAdmin (http://localhost/phpmyadmin)",
                            step3 = "Run Database/StarEventsDB_Schema.sql in phpMyAdmin SQL tab",
                            step4 = "Check connection string in appsettings.json",
                            step5 = "Make sure port 3306 is not blocked by firewall"
                        }
                    });
                }

                // Test if tables exist
                try
                {
                    string testQuery = @"
                        SELECT 
                            (SELECT COUNT(*) FROM Users) as UserCount,
                            (SELECT COUNT(*) FROM Events) as EventCount,
                            (SELECT COUNT(*) FROM Tickets) as TicketCount,
                            (SELECT COUNT(*) FROM Payments) as PaymentCount,
                            (SELECT COUNT(*) FROM Discounts) as DiscountCount";

                    var results = await _dbHelper.ExecuteReaderAsync(testQuery);
                    
                    if (results.Count > 0)
                    {
                        var stats = results[0];
                        return Json(new
                        {
                            success = true,
                            message = "? Database connection successful!",
                            details = message,
                            connectionString = _dbHelper.GetConnectionString(),
                            databaseStats = new
                            {
                                totalUsers = stats["UserCount"],
                                totalEvents = stats["EventCount"],
                                totalTickets = stats["TicketCount"],
                                totalPayments = stats["PaymentCount"],
                                totalDiscounts = stats["DiscountCount"]
                            },
                            nextSteps = new
                            {
                                login = "Try logging in with: admin@starevents.lk / admin123",
                                browse = "Browse events at /Events/Index",
                                dashboard = "Access admin dashboard at /Admin/Dashboard"
                            }
                        });
                    }
                }
                catch (Exception tableEx)
                {
                    return Json(new
                    {
                        success = false,
                        message = "?? Connected but tables missing",
                        error = tableEx.Message,
                        connectionString = _dbHelper.GetConnectionString(),
                        recommendation = "Database connected but tables don't exist. Run the SQL script from Database/StarEventsDB_Schema.sql in phpMyAdmin."
                    });
                }

                return Json(new
                {
                    success = true,
                    message = message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database connection test failed");
                
                return Json(new
                {
                    success = false,
                    message = "? Connection test error",
                    error = ex.Message,
                    stackTrace = ex.StackTrace,
                    connectionString = _dbHelper.GetConnectionString(),
                    xamppChecklist = new
                    {
                        step1 = "Open XAMPP Control Panel",
                        step2 = "Click 'Start' next to MySQL (should turn green)",
                        step3 = "Open phpMyAdmin: http://localhost/phpmyadmin",
                        step4 = "Create database 'starevents_db' if it doesn't exist",
                        step5 = "Run the SQL script from Database/StarEventsDB_Schema.sql"
                    }
                });
            }
        }

        // Quick Database Status Check with visual UI
        public async Task<IActionResult> DbStatus()
        {
            try
            {
                var (success, message) = await _dbHelper.TestConnectionWithDetailsAsync();
                
                ViewBag.IsConnected = success;
                ViewBag.ConnectionMessage = message;
                ViewBag.ConnectionString = _dbHelper.GetConnectionString();
                
                if (success)
                {
                    try
                    {
                        // Check table count
                        string query = "SELECT COUNT(*) as TableCount FROM information_schema.tables WHERE table_schema = 'starevents_db'";
                        var result = await _dbHelper.ExecuteScalarAsync(query);
                        ViewBag.TableCount = Convert.ToInt32(result);
                        
                        // Check user count
                        string userQuery = "SELECT COUNT(*) FROM Users";
                        var userCount = await _dbHelper.ExecuteScalarAsync(userQuery);
                        ViewBag.UserCount = Convert.ToInt32(userCount);
                        
                        // Check event count
                        string eventQuery = "SELECT COUNT(*) FROM Events";
                        var eventCount = await _dbHelper.ExecuteScalarAsync(eventQuery);
                        ViewBag.EventCount = Convert.ToInt32(eventCount);
                        
                        ViewBag.AllTablesPresent = ViewBag.TableCount == 8;
                    }
                    catch (Exception ex)
                    {
                        ViewBag.DatabaseError = ex.Message;
                        _logger.LogError(ex, "Error checking database tables");
                    }
                }
                
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.IsConnected = false;
                ViewBag.Error = ex.Message;
                ViewBag.ConnectionString = _dbHelper.GetConnectionString();
                _logger.LogError(ex, "DbStatus check failed");
                return View();
            }
        }

        // New Diagnostics page with step-by-step guide
        public IActionResult Diagnostics()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
