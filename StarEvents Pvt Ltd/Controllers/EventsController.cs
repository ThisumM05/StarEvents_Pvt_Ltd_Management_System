// File: EventsController.cs
// Description: Controller for browsing and viewing events (search, filters, details).

using Microsoft.AspNetCore.Mvc;
using StarEvents_Pvt_Ltd.Data;
using StarEvents_Pvt_Ltd.Models;
using StarEvents_Pvt_Ltd.ViewModels;

namespace StarEvents_Pvt_Ltd.Controllers
{
    /// <summary>
    /// Events Controller - handles event browsing and search
    /// Demonstrates HIGH COHESION - only handles event viewing operations
    /// </summary>
    public class EventsController : Controller
    {
        private readonly DatabaseHelper _dbHelper;

        public EventsController(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        // GET: Events
        public async Task<IActionResult> Index(string? searchTerm, string? category, string? city, DateTime? eventDate)
        {
            var viewModel = new EventListViewModel
            {
                SearchTerm = searchTerm,
                Category = category,
                City = city,
                EventDate = eventDate
            };

            try
            {
                // Build dynamic query
                string query = @"
                    SELECT EventId, EventName, Description, Category, EventDate, EventTime, 
                           Location, City, Venue, TotalSeats, AvailableSeats, TicketPrice, 
                           ImageUrl, OrganizerId, CreatedAt, IsActive
                    FROM Events
                    WHERE IsActive = 1";

                var parameters = new Dictionary<string, object>();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query += " AND (EventName LIKE @SearchTerm OR Description LIKE @SearchTerm)";
                    parameters.Add("@SearchTerm", $"%{searchTerm}%");
                }

                if (!string.IsNullOrWhiteSpace(category))
                {
                    query += " AND Category = @Category";
                    parameters.Add("@Category", category);
                }

                if (!string.IsNullOrWhiteSpace(city))
                {
                    query += " AND City = @City";
                    parameters.Add("@City", city);
                }

                if (eventDate.HasValue)
                {
                    query += " AND DATE(EventDate) = @EventDate";
                    parameters.Add("@EventDate", eventDate.Value.Date);
                }

                query += " ORDER BY EventDate ASC";

                var results = await _dbHelper.ExecuteReaderAsync(query, parameters.Count > 0 ? parameters : null);

                foreach (var row in results)
                {
                    var evt = new Event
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
                        AvailableSeats = Convert.ToInt32(row["AvailableSeats"]),
                        TicketPrice = Convert.ToDecimal(row["TicketPrice"]),
                        ImageUrl = row["ImageUrl"]?.ToString(),
                        OrganizerId = Convert.ToInt32(row["OrganizerId"]),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                        IsActive = Convert.ToBoolean(row["IsActive"])
                    };
                    viewModel.Events.Add(evt);
                }

                // Get distinct categories for filter
                string categoriesQuery = "SELECT DISTINCT Category FROM Events WHERE IsActive = 1 ORDER BY Category";
                var categoryResults = await _dbHelper.ExecuteReaderAsync(categoriesQuery);
                viewModel.Categories = categoryResults.Select(r => r["Category"].ToString() ?? "").ToList();

                // Get distinct cities for filter
                string citiesQuery = "SELECT DISTINCT City FROM Events WHERE IsActive = 1 ORDER BY City";
                var cityResults = await _dbHelper.ExecuteReaderAsync(citiesQuery);
                viewModel.Cities = cityResults.Select(r => r["City"].ToString() ?? "").ToList();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(viewModel);
            }
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                string query = @"
                    SELECT e.*, CONCAT(u.FirstName, ' ', u.LastName) as OrganizerName
                    FROM Events e
                    INNER JOIN Users u ON e.OrganizerId = u.UserId
                    WHERE e.EventId = @EventId";

                var parameters = new Dictionary<string, object> { { "@EventId", id } };
                var results = await _dbHelper.ExecuteReaderAsync(query, parameters);

                if (results.Count == 0)
                {
                    return NotFound();
                }

                var row = results[0];
                var viewModel = new EventDetailsViewModel
                {
                    Event = new Event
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
                        AvailableSeats = Convert.ToInt32(row["AvailableSeats"]),
                        TicketPrice = Convert.ToDecimal(row["TicketPrice"]),
                        ImageUrl = row["ImageUrl"]?.ToString(),
                        OrganizerId = Convert.ToInt32(row["OrganizerId"]),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                        IsActive = Convert.ToBoolean(row["IsActive"])
                    },
                    OrganizerName = row["OrganizerName"].ToString() ?? ""
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}
