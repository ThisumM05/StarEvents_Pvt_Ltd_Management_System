// File: AccountController.cs
// Description: Controller responsible for user authentication: login, register, logout and profile management.

using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StarEvents_Pvt_Ltd.Data;
using StarEvents_Pvt_Ltd.Models;
using StarEvents_Pvt_Ltd.ViewModels;

namespace StarEvents_Pvt_Ltd.Controllers
{
    /// <summary>
    /// Account Controller - handles user registration, login, logout
    /// Demonstrates LOOSE COUPLING with dependency injection
    /// HIGH COHESION - only handles authentication/authorization
    /// </summary>
    public class AccountController : Controller
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly IConfiguration _configuration;

        // Constructor injection - demonstrates LOOSE COUPLING
        public AccountController(DatabaseHelper dbHelper, IConfiguration configuration)
        {
            _dbHelper = dbHelper;
            _configuration = configuration;
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                string query = @"SELECT UserId, FirstName, LastName, Email, UserType, Password 
                                FROM Users 
                                WHERE Email = @Email AND IsActive = 1";

                var parameters = new Dictionary<string, object>
                {
                    { "@Email", model.Email }
                };

                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                if (results.Count > 0)
                {
                    var user = results[0];
                    string storedPassword = user["Password"].ToString() ?? "";

                    // Simple password check (in production, use proper hashing like BCrypt)
                    if (storedPassword == model.Password)
                    {
                        // Set session
                        HttpContext.Session.SetInt32("UserId", Convert.ToInt32(user["UserId"]));
                        HttpContext.Session.SetString("UserName", $"{user["FirstName"]} {user["LastName"]}");
                        HttpContext.Session.SetString("UserType", user["UserType"].ToString() ?? "");
                        HttpContext.Session.SetString("Email", user["Email"].ToString() ?? "");

                        // Redirect based on user type
                        string userType = user["UserType"].ToString() ?? "";
                        if (userType == "Admin")
                        {
                            return RedirectToAction("Dashboard", "Admin");
                        }
                        else if (userType == "Organizer")
                        {
                            return RedirectToAction("Dashboard", "Organizer");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Events");
                        }
                    }
                }

                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred during login: " + ex.Message);
                return View(model);
            }
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Check if email already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                var checkParams = new Dictionary<string, object> { { "@Email", model.Email } };
                var emailCount = await _dbHelper.ExecuteScalarAsync(checkQuery, checkParams);

                if (Convert.ToInt32(emailCount) > 0)
                {
                    ModelState.AddModelError("Email", "Email already exists");
                    return View(model);
                }

                // Insert into Users table
                string insertUserQuery = @"
                    INSERT INTO Users (FirstName, LastName, Email, Password, PhoneNumber, UserType, CreatedAt, IsActive)
                    VALUES (@FirstName, @LastName, @Email, @Password, @PhoneNumber, @UserType, @CreatedAt, 1);
                    SELECT LAST_INSERT_ID();";

                var userParams = new Dictionary<string, object>
                {
                    { "@FirstName", model.FirstName },
                    { "@LastName", model.LastName },
                    { "@Email", model.Email },
                    { "@Password", model.Password }, // In production, hash this!
                    { "@PhoneNumber", model.PhoneNumber ?? "" },
                    { "@UserType", model.UserType },
                    { "@CreatedAt", DateTime.Now }
                };

                var userId = await _dbHelper.ExecuteScalarAsync(insertUserQuery, userParams);
                int newUserId = Convert.ToInt32(userId);

                // Insert into specific user type table
                if (model.UserType == "Customer")
                {
                    string insertCustomerQuery = @"
                        INSERT INTO Customers (UserId, LoyaltyPoints, TotalSpent)
                        VALUES (@UserId, 0, 0)";
                    
                    var customerParams = new Dictionary<string, object> { { "@UserId", newUserId } };
                    await _dbHelper.ExecuteNonQueryAsync(insertCustomerQuery, customerParams);
                }
                else if (model.UserType == "Organizer")
                {
                    string insertOrganizerQuery = @"
                        INSERT INTO Organizers (UserId, CompanyName, Address, IsVerified, TotalRevenue)
                        VALUES (@UserId, @CompanyName, @Address, 0, 0)";
                    
                    var organizerParams = new Dictionary<string, object>
                    {
                        { "@UserId", newUserId },
                        { "@CompanyName", model.CompanyName ?? "" },
                        { "@Address", model.Address ?? "" }
                    };
                    await _dbHelper.ExecuteNonQueryAsync(insertOrganizerQuery, organizerParams);
                }

                TempData["SuccessMessage"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred during registration: " + ex.Message);
                return View(model);
            }
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Profile
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            try
            {
                string query = "SELECT * FROM Users WHERE UserId = @UserId";
                var parameters = new Dictionary<string, object> { { "@UserId", userId.Value } };
                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                if (results.Count > 0)
                {
                    ViewBag.User = results[0];
                    return View();
                }

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}
