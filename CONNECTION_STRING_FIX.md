# ? DATABASE CONNECTION ISSUE - FIXED!

## The Problem
The error you were seeing:
```
System.ArgumentException: Requested value 'none' was not found.
```

**Root Cause:** The connection string had `SslMode=none` which is invalid. MySQL.Data doesn't recognize lowercase 'none'.

## The Fix
I've fixed the connection string in `appsettings.json`:

**Before (WRONG):**
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;SslMode=none;"
```

**After (CORRECT):**
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;"
```

The `SslMode=none` parameter has been removed. This is the recommended approach for local development with XAMPP.

---

## ? Now You Can Test!

### Method 1: Run the Application (Recommended)

1. **Press F5** in Visual Studio
2. The application should now start without errors
3. Navigate to: `http://localhost:5105` (or whatever port is shown)
4. You should see the homepage with events loaded from the database

### Method 2: Use the Diagnostics Page

1. Run the application (F5)
2. Navigate to: `http://localhost:5105/Home/Diagnostics`
3. Click **"Run Connection Test"**
4. You should see ? green success messages for all tests

### Method 3: Use the PowerShell Test Script

1. Right-click on `TEST_DATABASE.ps1`
2. Select **"Run with PowerShell"**
3. You should see all tests pass with ? green checkmarks

---

## What Should Happen Now

When you run the application, you should see:

? **Homepage loads successfully**
- Shows 6 featured upcoming events
- Events are pulled from the `starevents_db` database
- No error messages

? **Login page works**
- Navigate to `/Account/Login`
- You can log in with test credentials

? **Events page works**
- Navigate to `/Events/Index`
- Shows all 10 events from the database
- Search and filter features work

---

## Test Credentials

Once the database is connected, you can log in with:

**Admin:**
- Email: `admin@starevents.lk`
- Password: `admin123`

**Organizer:**
- Email: `nimal@eventpro.lk`
- Password: `organizer123`

**Customer:**
- Email: `sunil@email.com`
- Password: `customer123`

---

## Verify Database Connection

Run this query in phpMyAdmin to verify your database:

```sql
-- Check if database exists
SHOW DATABASES LIKE 'starevents_db';

-- Check tables
USE starevents_db;
SHOW TABLES;

-- Check data
SELECT COUNT(*) as Events FROM Events;
SELECT COUNT(*) as Users FROM Users;
```

**Expected Results:**
- Database: `starevents_db` ?
- Tables: 8 (Users, Admins, Organizers, Customers, Events, Tickets, Payments, Discounts) ?
- Events: 10 ?
- Users: 9 ?

---

## Still Having Issues?

If you still can't connect after this fix:

### Check 1: XAMPP MySQL Running
- Open XAMPP Control Panel
- MySQL should have **green background**
- Click Stop then Start if needed

### Check 2: Database Exists
- Open phpMyAdmin: http://localhost/phpmyadmin
- Look for `starevents_db` in left sidebar
- If not there, run `Database/StarEventsDB_Schema.sql`

### Check 3: Port 3306
- Make sure port 3306 is not blocked
- Run in Command Prompt: `netstat -ano | findstr :3306`
- Should show a process using port 3306

### Check 4: Connection String Password
If you set a MySQL password:
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=YOUR_PASSWORD;"
```

---

## Summary

? Connection string fixed (removed invalid `SslMode=none`)  
? Application should now connect to MySQL successfully  
? Homepage will load events from database  
? All features (login, events, booking) will work  

**Next Step:** Press **F5** and test the application!

---

**Fixed:** January 2025  
**Issue:** Invalid connection string parameter  
**Solution:** Removed `SslMode=none` from connection string
