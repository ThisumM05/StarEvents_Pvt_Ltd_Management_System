# StarEvents Pvt Ltd - Complete Setup Guide

## Quick Start Guide

### Step 1: Database Setup (XAMPP MySQL)

1. **Start XAMPP**
   - Open XAMPP Control Panel
   - Start **Apache** and **MySQL** services

2. **Create Database**
   - Open phpMyAdmin: http://localhost/phpmyadmin
   - Click on "SQL" tab
   - Copy and paste the entire content from `Database/StarEventsDB_Schema.sql`
   - Click "Go" to execute

3. **Verify Database**
   - You should see `starevents_db` database in the left panel
   - It should contain 8 tables: Users, Admins, Organizers, Customers, Events, Discounts, Tickets, Payments
   - Sample data should be automatically inserted

### Step 2: Configure Connection String

1. Open `appsettings.json`
2. The default connection string is configured for XAMPP:
   ```json
   "DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;SslMode=none;"
   ```
3. **If you have a password set for MySQL root user**, update the `Password=` part

### Step 3: Build and Run

1. Open the solution in Visual Studio 2022
2. Press **F5** or click the green "Run" button
3. The application will open in your default browser

### Step 4: Test the Application

#### Test User Accounts (Already in Database):

**Admin Account:**
- Email: `admin@starevents.lk`
- Password: `admin123`
- Access: Full system control, reports, user management

**Organizer Accounts:**
- Email: `nimal@eventpro.lk`
- Password: `organizer123`
- Access: Create/manage events, view reports

**Customer Accounts:**
- Email: `sunil@email.com`
- Password: `customer123`
- Access: Browse events, book tickets, view bookings

---

## Features to Test

### As a Customer:
1. ? Register new account
2. ? Login
3. ? Browse events
4. ? Search/filter events by category, city, date
5. ? View event details
6. ? Book tickets (multiple quantity)
7. ? Apply discount codes (try: WELCOME10, EARLYBIRD, FLASH1000)
8. ? Complete payment (simulated)
9. ? View QR-coded e-ticket
10. ? View booking history

### As an Organizer:
1. ? View dashboard with statistics
2. ? Create new event
3. ? Edit existing events
4. ? View event performance reports
5. ? Track ticket sales
6. ? View revenue reports

### As an Admin:
1. ? View system dashboard
2. ? Manage users (activate/deactivate)
3. ? Monitor all events
4. ? View all bookings
5. ? Create discount codes
6. ? Generate sales reports
7. ? View system statistics

---

## Available Discount Codes

| Code | Type | Value | Min Purchase | Valid Until |
|------|------|-------|--------------|-------------|
| WELCOME10 | Percentage | 10% | LKR 1,000 | Dec 31, 2025 |
| NEWYEAR2025 | Percentage | 15% | LKR 2,000 | Jan 31, 2025 |
| EARLYBIRD | Fixed | LKR 500 | LKR 1,500 | Jun 30, 2025 |
| LOYALTY20 | Percentage | 20% | LKR 3,000 | Dec 31, 2025 |
| FLASH1000 | Fixed | LKR 1,000 | LKR 2,500 | Feb 15, 2025 |

---

## Sample Events in Database

1. **Colombo Music Festival 2025** - Feb 15, 2025
2. **Tech Summit Sri Lanka** - Feb 20, 2025
3. **Kandy Cricket Match - SL vs India** - Feb 25, 2025
4. **Art Exhibition Galle** - Mar 1, 2025
5. **Stand-up Comedy Night** - Mar 5, 2025
6. **Negombo Beach Music Concert** - Mar 10, 2025
7. **Startup Pitch Competition** - Mar 15, 2025
8. **Colombo Marathon 2025** - Mar 20, 2025
9. **Traditional Dance Festival** - Mar 25, 2025
10. **Food & Music Festival** - Apr 1, 2025

---

## OOP Principles Demonstrated

### 1. Encapsulation ?
- **Location**: All Model classes (`User.cs`, `Event.cs`, `Ticket.cs`, etc.)
- **Example**: Private fields with public properties, computed properties
```csharp
public string FullName => $"{FirstName} {LastName}";
public decimal OccupancyPercentage => TotalSeats > 0 ? (SoldSeats * 100.0m / TotalSeats) : 0;
```

### 2. Abstraction ?
- **Location**: Interfaces folder
- **Interfaces**:
  - `IPaymentGateway` - Payment processing abstraction
  - `IReportService` - Reporting abstraction
  - `IQRCodeService` - QR code generation abstraction
- **Benefit**: Easy to swap implementations without changing controllers

### 3. Inheritance ?
- **Location**: Models folder
- **Hierarchy**:
  ```
  User (Abstract Base Class)
  ??? Admin
  ??? Organizer
  ??? Customer
  ```
- **Example**: All derive from `User`, inherit common properties, override virtual methods

### 4. High Cohesion ?
- **Examples**:
  - `DatabaseHelper` - Only database operations
  - `QRCodeService` - Only QR code operations
  - Each controller handles specific domain (Account, Events, Booking, etc.)

### 5. Loose Coupling ?
- **Implementation**: Dependency Injection in `Program.cs`
```csharp
builder.Services.AddScoped<IPaymentGateway, CreditCardPaymentGateway>();
builder.Services.AddScoped<IQRCodeService, QRCodeService>();
builder.Services.AddScoped<IReportService, ReportService>();
```
- **Benefit**: Can easily change implementations without modifying controllers

---

## Troubleshooting

### Database Connection Issues:
- **Error**: "Unable to connect to database"
- **Solution**: 
  1. Verify MySQL is running in XAMPP
  2. Check connection string in `appsettings.json`
  3. Verify database `starevents_db` exists

### Build Errors:
- **Error**: Package not found
- **Solution**: Right-click solution ? Restore NuGet Packages

### QR Code not generating:
- **Error**: QR code path is null
- **Solution**: Ensure `wwwroot/qrcodes` folder exists (created automatically on first booking)

### Session not working:
- **Error**: User logged out immediately
- **Solution**: Ensure `app.UseSession()` is in `Program.cs` before `app.UseAuthorization()`

---

## Project Structure Overview

```
StarEvents Pvt Ltd/
?
??? Controllers/          # MVC Controllers (Request handling)
?   ??? HomeController
?   ??? AccountController
?   ??? EventsController
?   ??? BookingController
?   ??? OrganizerController
?   ??? AdminController
?
??? Models/              # Domain Models (Encapsulation, Inheritance)
?   ??? User (Base)
?   ??? Admin
?   ??? Organizer
?   ??? Customer
?   ??? Event
?   ??? Ticket
?   ??? Payment
?   ??? Discount
?
??? Interfaces/          # Abstractions (Loose Coupling)
?   ??? IPaymentGateway
?   ??? IReportService
?   ??? IQRCodeService
?
??? Services/            # Service Implementations
?   ??? CreditCardPaymentGateway
?   ??? PayPalPaymentGateway
?   ??? QRCodeService
?   ??? ReportService
?
??? ViewModels/          # Data Transfer Objects
?   ??? AccountViewModels
?   ??? EventViewModels
?   ??? BookingViewModels
?
??? Data/                # Data Access (High Cohesion)
?   ??? DatabaseHelper
?
??? Views/               # Razor Views (UI)
?   ??? Home/
?   ??? Account/
?   ??? Events/
?   ??? Booking/
?   ??? Organizer/
?   ??? Admin/
?   ??? Shared/
?
??? Database/            # Database Scripts
    ??? StarEventsDB_Schema.sql
```

---

## Next Steps / Extensions

### Suggested Enhancements:
1. **Email Notifications**: Send booking confirmations via email
2. **Password Hashing**: Implement BCrypt for secure password storage
3. **Image Upload**: Allow organizers to upload event images
4. **Advanced Search**: Add price range, rating filters
5. **Reviews**: Let customers rate and review events
6. **Mobile App**: QR code scanner for event entry
7. **Payment Gateway**: Integrate real payment APIs (PayHere, Stripe)
8. **Analytics**: Advanced charts and graphs for reports
9. **Social Sharing**: Share events on social media
10. **Multi-language**: Sinhala, Tamil, English support

---

## Support & Contact

For technical support or questions:
- Email: info@starevents.lk
- Documentation: README.md
- Database Schema: Database/StarEventsDB_Schema.sql

---

**Version**: 1.0  
**Last Updated**: January 2025  
**Framework**: ASP.NET Core 8.0 MVC  
**Database**: MySQL 8.0  

---

## License

This project is created for educational purposes as part of a university assignment demonstrating OOP principles in ASP.NET MVC.

**Created for**: StarEvents Pvt Ltd, Sri Lanka
