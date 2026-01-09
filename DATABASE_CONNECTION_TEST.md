# Database Connection Testing Guide

## Quick Test Methods

### Method 1: Browser-Based Test (Recommended)

1. **Start the Application** (Press F5 in Visual Studio)

2. **Navigate to Database Status Page**:
   ```
   https://localhost:XXXX/Home/DbStatus
   ```
   This will show you a detailed status page with:
   - Connection status (Connected/Failed)
   - Number of tables in database
   - Number of users
   - Troubleshooting steps if connection fails

3. **Run Detailed JSON Test**:
   ```
   https://localhost:XXXX/Home/TestConnection
   ```
   This returns a JSON response with:
   - Connection details
   - Database statistics (user count, event count, etc.)
   - Troubleshooting recommendations

### Method 2: Command Line Test

1. **Open Terminal/PowerShell** in the project directory

2. **Run the application**:
   ```powershell
   dotnet run --project "StarEvents Pvt Ltd\StarEvents Pvt Ltd.csproj"
   ```

3. **Navigate to the test URL** in your browser

### Method 3: phpMyAdmin Direct Test

1. **Open phpMyAdmin**: http://localhost/phpmyadmin

2. **Check if database exists**:
   - Look for `starevents_db` in the left sidebar
   - Click on it to verify tables exist

3. **Run a test query**:
   ```sql
   SELECT COUNT(*) as UserCount FROM Users;
   SELECT COUNT(*) as EventCount FROM Events;
   ```

---

## Troubleshooting Common Issues

### ? Error: "Unable to connect to any of the specified MySQL hosts"

**Solution:**
1. Open XAMPP Control Panel
2. Click **Start** next to MySQL
3. Wait until it shows **running** (green highlight)
4. Refresh the test page

### ? Error: "Unknown database 'starevents_db'"

**Solution:**
1. Open phpMyAdmin: http://localhost/phpmyadmin
2. Click **SQL** tab
3. Copy the entire content from `Database/StarEventsDB_Schema.sql`
4. Paste and click **Go**
5. Verify `starevents_db` appears in left sidebar

### ? Error: "Access denied for user 'root'@'localhost'"

**Solution:**
1. Open `StarEvents Pvt Ltd/appsettings.json`
2. Update the connection string with your MySQL password:
   ```json
   "DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=YOUR_PASSWORD;SslMode=none;"
   ```
3. Restart the application

### ? Error: "Table 'starevents_db.Users' doesn't exist"

**Solution:**
The database was created but tables weren't. Run the SQL script:
1. Open the entire `Database/StarEventsDB_Schema.sql` file
2. Copy all content
3. Execute in phpMyAdmin SQL tab

---

## Expected Test Results

### ? Successful Connection (JSON Response):
```json
{
  "success": true,
  "message": "? Database connection successful!",
  "connectionDetails": {
    "server": "localhost:3306",
    "database": "starevents_db",
    "user": "root",
    "status": "Connected"
  },
  "databaseStats": {
    "totalUsers": 9,
    "totalEvents": 10,
    "totalTickets": 5,
    "totalPayments": 5,
    "totalDiscounts": 5
  }
}
```

### ? Successful Connection (Status Page):
- Green header with "Database Connected Successfully!"
- Shows 8 tables in database
- Shows user count
- Displays connection string
- Shows "ONLINE" status

---

## Test URLs Reference

| URL | Purpose |
|-----|---------|
| `/Home/DbStatus` | Visual status page with troubleshooting |
| `/Home/TestConnection` | Detailed JSON test response |
| `/Home/Index` | Homepage (also tests DB connection) |
| `/Account/Login` | Login page (requires DB) |
| `/Events/Index` | Events listing (requires DB) |

---

## Manual Database Verification

### Check Database Exists:
```sql
SHOW DATABASES LIKE 'starevents_db';
```

### Check Tables Exist:
```sql
USE starevents_db;
SHOW TABLES;
```
Expected: 8 tables (Users, Admins, Organizers, Customers, Events, Tickets, Payments, Discounts)

### Check Sample Data:
```sql
SELECT COUNT(*) FROM Users;      -- Should return 9 (1 admin, 3 organizers, 5 customers)
SELECT COUNT(*) FROM Events;     -- Should return 10
SELECT COUNT(*) FROM Discounts;  -- Should return 5
```

---

## Connection String Variations

### Default (No Password):
```
Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;SslMode=none;
```

### With Password:
```
Server=localhost;Port=3306;Database=starevents_db;User=root;Password=yourpassword;SslMode=none;
```

### Different Port:
```
Server=localhost;Port=3307;Database=starevents_db;User=root;Password=;SslMode=none;
```

---

## Integration with Application

The database connection is tested automatically in several places:

1. **Homepage (`/`)**: Loads featured events
2. **Login**: Queries user table
3. **Events Page**: Lists all events
4. **Booking**: Creates tickets and payments

If any of these pages work, your database connection is working!

---

## Quick Checklist

- [ ] XAMPP is running
- [ ] MySQL service is started (green in XAMPP)
- [ ] Database `starevents_db` exists
- [ ] All 8 tables are created
- [ ] Sample data is inserted
- [ ] Connection string is correct in `appsettings.json`
- [ ] Application can run without errors

---

## Getting Help

If you're still experiencing issues:

1. **Check XAMPP Logs**:
   - XAMPP Control Panel ? Logs button next to MySQL
   
2. **Check Application Logs**:
   - Look for error messages in Visual Studio Output window
   
3. **Test Connection String**:
   - Navigate to `/Home/TestConnection` for detailed diagnostics

---

**Updated**: January 2025  
**Application**: StarEvents Pvt Ltd  
**Database**: MySQL 8.0 via XAMPP
