// File: BookingController.cs
// Description: Controller responsible for ticket booking, payment processing and ticket confirmation.

using Microsoft.AspNetCore.Mvc; // MVC controller base
using StarEvents_Pvt_Ltd.Data; // Database helper access
using StarEvents_Pvt_Ltd.Interfaces; // Interfaces for payment and QR services
using StarEvents_Pvt_Ltd.Models; // Domain models (Ticket, Discount, Payment, etc.)
using StarEvents_Pvt_Ltd.ViewModels; // View models used by views

namespace StarEvents_Pvt_Ltd.Controllers
{
    /// <summary>
    /// Booking Controller - handles ticket booking and payment
    /// Demonstrates LOOSE COUPLING with dependency injection of payment gateway
    /// </summary>
    public class BookingController : Controller
    {
        // Private fields for injected services
        private readonly DatabaseHelper _dbHelper; // helper for DB operations
        private readonly IPaymentGateway _paymentGateway; // payment processing abstraction
        private readonly IQRCodeService _qrCodeService; // QR code generation abstraction

        // Constructor injection - LOOSE COUPLING
        public BookingController(DatabaseHelper dbHelper, IPaymentGateway paymentGateway, IQRCodeService qrCodeService)
        {
            // assingn services to local fields
            _dbHelper = dbHelper;
            _paymentGateway = paymentGateway;
            _qrCodeService = qrCodeService;
        }

        // GET: Booking/Book/5
        public async Task<IActionResult> Book(int id)
        {
            // Check user session - booking requires authentication
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                // Not logged in - set error and redirect to login
                TempData["Error"] = "Please login to book tickets";
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Query to retrieve active event details by id
                string query = "SELECT * FROM Events WHERE EventId = @EventId AND IsActive = 1";
                var parameters = new Dictionary<string, object> { { "@EventId", id } };

                // Execute reader to get event rows
                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                // If no event found return 404
                if (results.Count == 0)
                {
                    return NotFound();
                }

                // Map first row to Event model used in BookingViewModel
                var row = results[0];
                var viewModel = new BookingViewModel
                {
                    Event = new Event
                    {
                        EventId = Convert.ToInt32(row["EventId"]), // event id
                        EventName = row["EventName"].ToString() ?? "", // name
                        Description = row["Description"].ToString() ?? "", // description
                        Category = row["Category"].ToString() ?? "", // category
                        EventDate = Convert.ToDateTime(row["EventDate"]), // date
                        EventTime = (TimeSpan)row["EventTime"], // time
                        Location = row["Location"].ToString() ?? "", // location string
                        City = row["City"].ToString() ?? "", // city
                        Venue = row["Venue"].ToString() ?? "", // venue
                        TotalSeats = Convert.ToInt32(row["TotalSeats"]), // total seats
                        AvailableSeats = Convert.ToInt32(row["AvailableSeats"]), // available seats
                        TicketPrice = Convert.ToDecimal(row["TicketPrice"]), // price per ticket
                        ImageUrl = row["ImageUrl"]?.ToString(), // optional image
                        OrganizerId = Convert.ToInt32(row["OrganizerId"]), // organizer id
                        IsActive = Convert.ToBoolean(row["IsActive"]) // active flag
                    },
                    Quantity = 1, // default quantity
                    UnitPrice = Convert.ToDecimal(row["TicketPrice"]) // set unit price
                };

                // Compute initial totals
                viewModel.TotalPrice = viewModel.UnitPrice * viewModel.Quantity;
                viewModel.FinalPrice = viewModel.TotalPrice; // no discount applied yet

                // Return booking view with populated view model
                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Capture error and show view with error message
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // POST: Booking/Book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(BookingViewModel model)
        {
            // Ensure user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Retrieve event to validate availability and get current price
                string eventQuery = "SELECT * FROM Events WHERE EventId = @EventId";
                var eventParams = new Dictionary<string, object> { { "@EventId", model.Event.EventId } };
                var eventResults = await _dbHelper.ExecuteReaderAsync(eventQuery, eventParams);

                // Validate event exists
                if (eventResults.Count == 0)
                {
                    ModelState.AddModelError("", "Event not found");
                    return View(model);
                }

                // Extract relevant fields
                var eventRow = eventResults[0];
                int availableSeats = Convert.ToInt32(eventRow["AvailableSeats"]);
                decimal ticketPrice = Convert.ToDecimal(eventRow["TicketPrice"]);

                // Check seat availability before booking
                if (availableSeats < model.Quantity)
                {
                    ModelState.AddModelError("", "Not enough seats available");
                    return View(model);
                }

                // Calculate base price and initialize discount variables
                decimal totalPrice = ticketPrice * model.Quantity;
                decimal discountAmount = 0;
                int? discountId = null;

                // If user provided a discount code, try to load and apply it
                if (!string.IsNullOrWhiteSpace(model.DiscountCode))
                {
                    // Query active discount by code
                    string discountQuery = "SELECT * FROM Discounts WHERE DiscountCode = @Code AND IsActive = 1";
                    var discountParams = new Dictionary<string, object> { { "@Code", model.DiscountCode } };
                    var discountResults = await _dbHelper.ExecuteReaderAsync(discountQuery, discountParams);

                    // If discount found map to Discount model and compute amount
                    if (discountResults.Count > 0)
                    {
                        var discountRow = discountResults[0];
                        var discount = new Discount
                        {
                            DiscountId = Convert.ToInt32(discountRow["DiscountId"]),
                            DiscountCode = discountRow["DiscountCode"].ToString() ?? "",
                            DiscountType = discountRow["DiscountType"].ToString() ?? "",
                            DiscountValue = Convert.ToDecimal(discountRow["DiscountValue"]),
                            ValidFrom = Convert.ToDateTime(discountRow["ValidFrom"]),
                            ValidTo = Convert.ToDateTime(discountRow["ValidTo"]),
                            MinimumPurchase = discountRow["MinimumPurchase"] != DBNull.Value 
                                ? Convert.ToDecimal(discountRow["MinimumPurchase"]) : null,
                            MaximumDiscount = discountRow["MaximumDiscount"] != DBNull.Value 
                                ? Convert.ToDecimal(discountRow["MaximumDiscount"]) : null,
                            UsageLimit = discountRow["UsageLimit"] != DBNull.Value 
                                ? Convert.ToInt32(discountRow["UsageLimit"]) : null,
                            UsedCount = Convert.ToInt32(discountRow["UsedCount"]),
                            IsActive = Convert.ToBoolean(discountRow["IsActive"])
                        };

                        // Use Discount model logic to compute discounted amount
                        discountAmount = discount.CalculateDiscountAmount(totalPrice);
                        discountId = discount.DiscountId;
                    }
                }

                // Final price after discount
                decimal finalPrice = totalPrice - discountAmount;

                // Generate unique ticket number using helper method
                string ticketNumber = Ticket.GenerateTicketNumber();

                // Insert ticket record into DB, return newly created id
                string insertTicketQuery = @"
                    INSERT INTO Tickets (EventId, CustomerId, TicketNumber, Quantity, UnitPrice, TotalPrice, 
                                        DiscountId, DiscountAmount, FinalPrice, BookingDate, Status)
                    VALUES (@EventId, @CustomerId, @TicketNumber, @Quantity, @UnitPrice, @TotalPrice,
                            @DiscountId, @DiscountAmount, @FinalPrice, @BookingDate, 'Pending');
                    SELECT LAST_INSERT_ID();";

                var ticketParams = new Dictionary<string, object>
                {
                    { "@EventId", model.Event.EventId },
                    { "@CustomerId", userId.Value },
                    { "@TicketNumber", ticketNumber },
                    { "@Quantity", model.Quantity },
                    { "@UnitPrice", ticketPrice },
                    { "@TotalPrice", totalPrice },
                    { "@DiscountId", discountId ?? (object)DBNull.Value },
                    { "@DiscountAmount", discountAmount },
                    { "@FinalPrice", finalPrice },
                    { "@BookingDate", DateTime.Now }
                };

                // Execute scalar to get last inserted ticket id
                var ticketId = await _dbHelper.ExecuteScalarAsync(insertTicketQuery, ticketParams);

                // Redirect to payment step with the new ticket id
                return RedirectToAction("Payment", new { id = Convert.ToInt32(ticketId) });
            }
            catch (Exception ex)
            {
                // Add model-level error and return view for user correction
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View(model);
            }
        }

        // GET: Booking/Payment/5
        public async Task<IActionResult> Payment(int id)
        {
            // Ensure user is authenticated
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Get ticket for this user to display amount
                string query = "SELECT * FROM Tickets WHERE TicketId = @TicketId AND CustomerId = @CustomerId";
                var parameters = new Dictionary<string, object>
                {
                    { "@TicketId", id },
                    { "@CustomerId", userId.Value }
                };

                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                // If ticket not found return 404
                if (results.Count == 0)
                {
                    return NotFound();
                }

                // Map to PaymentViewModel for the view
                var row = results[0];
                var viewModel = new PaymentViewModel
                {
                    TicketId = id,
                    Amount = Convert.ToDecimal(row["FinalPrice"]),
                    PaymentMethod = "CreditCard"
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Show error info on view
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // POST: Booking/Payment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Payment(PaymentViewModel model)
        {
            // Check authentication
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // SIMPLIFIED PAYMENT - Always successful, no validation
                bool paymentSuccess = true; // stubbed payment result

                // Generate a transaction id and set status
                string transactionId = Models.Payment.GenerateTransactionId();
                string status = "Completed"; // simulated successful payment

                // Insert payment into Payments table
                string insertPaymentQuery = @"
                    INSERT INTO Payments (TicketId, CustomerId, TransactionId, Amount, PaymentMethod, Status, PaymentDate)
                    VALUES (@TicketId, @CustomerId, @TransactionId, @Amount, @PaymentMethod, @Status, @PaymentDate)";

                var paymentParams = new Dictionary<string, object>
                {
                    { "@TicketId", model.TicketId },
                    { "@CustomerId", userId.Value },
                    { "@TransactionId", transactionId },
                    { "@Amount", model.Amount },
                    { "@PaymentMethod", "CreditCard" },
                    { "@Status", status },
                    { "@PaymentDate", DateTime.Now }
                };

                await _dbHelper.ExecuteNonQueryAsync(insertPaymentQuery, paymentParams);

                // Mark ticket as confirmed
                string updateTicketQuery = "UPDATE Tickets SET Status = 'Confirmed' WHERE TicketId = @TicketId";
                await _dbHelper.ExecuteNonQueryAsync(updateTicketQuery,
                    new Dictionary<string, object> { { "@TicketId", model.TicketId } });

                // Fetch ticket to update related event seats and generate QR
                string getTicketQuery = "SELECT EventId, Quantity FROM Tickets WHERE TicketId = @TicketId";
                var ticketResults = await _dbHelper.ExecuteReaderAsync(getTicketQuery,
                    new Dictionary<string, object> { { "@TicketId", model.TicketId } });

                if (ticketResults.Count > 0)
                {
                    // Extract event id and quantity from ticket row
                    int eventId = Convert.ToInt32(ticketResults[0]["EventId"]);
                    int quantity = Convert.ToInt32(ticketResults[0]["Quantity"]);

                    // Decrement available seats for the event
                    string updateSeatsQuery = @"
                        UPDATE Events 
                        SET AvailableSeats = AvailableSeats - @Quantity 
                        WHERE EventId = @EventId";

                    await _dbHelper.ExecuteNonQueryAsync(updateSeatsQuery, new Dictionary<string, object>
                    {
                        { "@Quantity", quantity },
                        { "@EventId", eventId }
                    });

                    // Generate QR code payload and persist file
                    string qrData = $"TICKET:{model.TicketId}|EVENT:{eventId}|CUSTOMER:{userId.Value}";
                    string qrFileName = $"ticket_{model.TicketId}.png";
                    string qrPath = _qrCodeService.SaveQRCodeToFile(qrData, qrFileName);

                    // Save QR path to ticket record so views can display it
                    string updateQRQuery = "UPDATE Tickets SET QRCodePath = @QRPath WHERE TicketId = @TicketId";
                    await _dbHelper.ExecuteNonQueryAsync(updateQRQuery, new Dictionary<string, object>
                    {
                        { "@QRPath", qrPath },
                        { "@TicketId", model.TicketId }
                    });
                }

                // Notify success and send user to confirmation page
                TempData["SuccessMessage"] = "Payment successful! Your ticket has been booked.";
                return RedirectToAction("Confirmation", new { id = model.TicketId });
            }
            catch (Exception ex)
            {
                // Return view with error for user
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View(model);
            }
        }

        // GET: Booking/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            // Confirm logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Retrieve ticket with event details for confirmation page
                string query = @"
                    SELECT t.*, e.EventName, e.EventDate, e.EventTime, e.Venue, e.City
                    FROM Tickets t
                    INNER JOIN Events e ON t.EventId = e.EventId
                    WHERE t.TicketId = @TicketId AND t.CustomerId = @CustomerId";

                var parameters = new Dictionary<string, object>
                {
                    { "@TicketId", id },
                    { "@CustomerId", userId.Value }
                };

                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                // Not found guard
                if (results.Count == 0)
                {
                    return NotFound();
                }

                // Place single ticket row into ViewBag for the view to display details
                ViewBag.Ticket = results[0];
                return View();
            }
            catch (Exception ex)
            {
                // Show error if something went wrong
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Booking/MyTickets
        public async Task<IActionResult> MyTickets()
        {
            // Ensures user is authenticated
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Retrievalle all tickets for the logged-in customer with related payment info
                string query = @"
                    SELECT t.*, e.EventName, e.EventDate, e.EventTime, e.Venue, e.City,
                           p.TransactionId, p.PaymentMethod, p.Status as PaymentStatus
                    FROM Tickets t
                    INNER JOIN Events e ON t.EventId = e.EventId
                    LEFT JOIN Payments p ON t.TicketId = p.TicketId
                    WHERE t.CustomerId = @CustomerId
                    ORDER BY t.BookingDate DESC";

                var parameters = new Dictionary<string, object> { { "@CustomerId", userId.Value } };
                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                // Pass ticket list to view via ViewBag
                ViewBag.Tickets = results;
                return View();
            }
            catch (Exception ex)
            {
                // Display error on page
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}
