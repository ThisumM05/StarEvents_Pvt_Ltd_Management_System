# StarEvents Pvt Ltd - Online Event Ticketing System

## Overview
StarEvents is a comprehensive online event ticketing web application built for StarEvents Pvt Ltd in Sri Lanka. The system allows customers to browse and book event tickets, organizers to create and manage events, and administrators to oversee the entire platform.

## Technology Stack
- **Framework**: ASP.NET Core 8.0 MVC
- **Language**: C#
- **Database**: MySQL 8.0 (via XAMPP)
- **UI**: Bootstrap 4, Font Awesome
- **Additional Libraries**: 
  - MySql.Data (9.5.0)
  - QRCoder (1.7.0)

## Object-Oriented Programming Principles Demonstrated

### 1. **Encapsulation**
- All model classes use private fields with public properties (getters/setters)
- Example: `User.cs`, `Event.cs`, `Ticket.cs`
- Computed properties like `FullName`, `OccupancyPercentage`, `IsSoldOut`

### 2. **Abstraction**
- **Interfaces**:
  - `IPaymentGateway` - Abstracts payment processing logic
  - `IReportService` - Abstracts report generation
  - `IQRCodeService` - Abstracts QR code generation
- Controllers depend on interfaces, not concrete implementations

### 3. **Inheritance**
- Base class: `User` (abstract)
- Derived classes: `Admin`, `Organizer`, `Customer`
- Each derived class inherits common properties and can override virtual methods

### 4. **High Cohesion**
- Each class has a single, well-defined responsibility
- `DatabaseHelper` - Only handles database operations
- `QRCodeService` - Only handles QR code generation
- Controllers are organized by functionality (Account, Events, Booking, Admin, Organizer)

### 5. **Loose Coupling**
- Dependency Injection used throughout
- Services are registered in `Program.cs`
- Controllers receive dependencies via constructor injection
- Easy to swap implementations (e.g., different payment gateways)

## System Features

### Customer Features
- User registration and login
- Browse events by category, city, or date
- View event details
- Book tickets with quantity selection
- Apply discount codes
- Secure payment processing
- Receive QR-coded e-tickets
- View booking history
- Earn loyalty points

### Organizer Features
- Organizer account registration
- Create and manage events
- Edit event details
- View event performance reports
- Track ticket sales
- Monitor revenue
- Dashboard with statistics

### Admin Features
- System-wide dashboard with statistics
- User management (view, activate/deactivate)
- Event management and monitoring
- Booking oversight
- Create and manage discount codes
- Generate comprehensive sales reports
- View system analytics

## Database Schema

### Tables
1. **Users** - Base table for all users
2. **Admins** - Admin-specific information
3. **Organizers** - Organizer-specific information
4. **Customers** - Customer-specific information (loyalty points, spending)
5. **Events** - Event information
6. **Tickets** - Booking records
7. **Payments** - Payment transactions
8. **Discounts** - Promotional discount codes

## Installation Instructions

### Prerequisites
1. Visual Studio 2022
2. .NET 8.0 SDK
3. XAMPP (for MySQL)

### Step 1: Setup Database
1. Start XAMPP and run MySQL
2. Open phpMyAdmin (http://localhost/phpmyadmin)
3. Create a new database or use the SQL script:
   - Navigate to `Database/StarEventsDB_Schema.sql`
   - Execute the entire script to create tables and insert sample data

### Step 2: Configure Connection String
1. Open `appsettings.json`
2. Update the connection string if needed:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;SslMode=none;"
   }
   ```
   - Default XAMPP MySQL uses `root` with no password
   - If you have set a password, update it in the connection string

### Step 3: Build and Run
1. Open the solution in Visual Studio 2022
2. Restore NuGet packages (should happen automatically)
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

### Step 4: Access the Application
- **URL**: https://localhost:XXXX (port will be shown in browser)
- **Demo Login Credentials**:
  - **Admin**: admin@starevents.lk / admin123
  - **Organizer**: nimal@eventpro.lk / organizer123
  - **Customer**: sunil@email.com / customer123

## Project Structure

```
StarEvents Pvt Ltd/
??? Controllers/
?   ??? HomeController.cs
?   ??? AccountController.cs
?   ??? EventsController.cs
?   ??? BookingController.cs
?   ??? OrganizerController.cs
?   ??? AdminController.cs
??? Models/
?   ??? User.cs (Base class)
?   ??? Admin.cs
?   ??? Organizer.cs
?   ??? Customer.cs
?   ??? Event.cs
?   ??? Ticket.cs
?   ??? Payment.cs
?   ??? Discount.cs
??? Interfaces/
?   ??? IPaymentGateway.cs
?   ??? IReportService.cs
?   ??? IQRCodeService.cs
??? Services/
?   ??? CreditCardPaymentGateway.cs
?   ??? PayPalPaymentGateway.cs
?   ??? QRCodeService.cs
?   ??? ReportService.cs
??? ViewModels/
?   ??? AccountViewModels.cs
?   ??? EventViewModels.cs
?   ??? BookingViewModels.cs
??? Data/
?   ??? DatabaseHelper.cs
??? Views/
?   ??? Home/
?   ??? Account/
?   ??? Events/
?   ??? Booking/
?   ??? Organizer/
?   ??? Admin/
?   ??? Shared/
??? Database/
    ??? StarEventsDB_Schema.sql
```

## Sample Data

The database script includes:
- 1 Admin user
- 3 Organizer users with verified companies
- 5 Customer users with loyalty points
- 10 Sample events (Music, Sports, Technology, Arts, Comedy)
- 5 Active discount codes
- 5 Sample bookings with payments

## Key Functionalities

### 1. User Management
- Role-based access (Admin, Organizer, Customer)
- Session-based authentication
- Profile management

### 2. Event Management
- CRUD operations for events
- Search and filter functionality
- Real-time seat availability tracking

### 3. Booking System
- Multi-ticket booking
- Discount code application
- Seat reservation logic

### 4. Payment Processing
- Multiple payment gateway support (abstracted)
- Transaction tracking
- Payment status management

### 5. QR Code Generation
- Unique QR code for each ticket
- Stored as image file
- Can be used for entry validation

### 6. Reporting
- Sales reports by date range
- Event performance analytics
- Organizer revenue reports
- System-wide statistics

## Security Features
- Password protection (Note: Use proper hashing like BCrypt in production)
- Session management
- Role-based authorization
- Input validation

## Future Enhancements
- Email notifications
- SMS integration
- Advanced analytics dashboard
- Event recommendations
- Review and rating system
- Multi-language support
- Payment gateway integration with real APIs
- QR code scanning mobile app

## Notes for Development
- The password storage is simplified for demonstration. In production, implement proper password hashing (BCrypt, Argon2)
- Payment processing is simulated. Integrate real payment gateways for production
- Add comprehensive error handling and logging
- Implement email service for booking confirmations
- Add file upload functionality for event images
- Implement proper authentication (ASP.NET Identity)

## Support
For issues or questions, contact: info@starevents.lk

---

**Developed by**: StarEvents Pvt Ltd Development Team  
**Version**: 1.0  
**Date**: January 2025
