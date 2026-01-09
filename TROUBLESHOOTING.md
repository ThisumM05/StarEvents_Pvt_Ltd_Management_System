# ?? Database Connection Troubleshooting Guide

## Issue: "Database doesn't connect to the system"

You've created the database in XAMPP MySQL but the application can't connect. Let's fix this step by step.

---

## ? Step-by-Step Solution

### Step 1: Verify XAMPP MySQL is Running

1. **Open XAMPP Control Panel**
   - Find XAMPP in your Start menu or desktop
   - Run as Administrator (right-click ? Run as administrator)

2. **Start MySQL Service**
   - Look for the "MySQL" row in XAMPP
   - Click the **Start** button
   - **Wait until** it shows **running** with a **green background**
   - Port should show: `3306`

3. **Check if MySQL is actually running**
   - Open Command Prompt
   - Run: `netstat -ano | findstr :3306`
   - You should see output showing port 3306 is in use
   - If nothing appears, MySQL is NOT running

**Common Issue:** Port 3306 already in use
- **Solution**: Change MySQL port in XAMPP
  - Click "Config" next to MySQL ? "my.ini"
  - Find line: `port=3306`
  - Change to: `port=3307`
  - Save and restart MySQL
  - Update connection string in appsettings.json: `Port=3307;`

---

### Step 2: Verify Database Exists

1. **Open phpMyAdmin**
   - In XAMPP, click **Admin** button next to MySQL
   - Or navigate to: http://localhost/phpmyadmin

2. **Check if database exists**
   - Look in the left sidebar
   - Find `starevents_db`
   - If you DON'T see it, continue to Step 3

3. **If database exists, check tables**
   - Click on `starevents_db`
   - You should see **8 tables**:
     - Users
     - Admins
     - Organizers
     - Customers
     - Events
     - Tickets
     - Payments
     - Discounts
   - If you see fewer tables, re-run the SQL script

---

### Step 3: Run the SQL Script (Create Database & Tables)

1. **Locate the SQL file**
   - Path: `D:\Desktop\StarEvents Pvt Ltd\Database\StarEventsDB_Schema.sql`
   - Open with Notepad++ or Visual Studio

2. **Copy the ENTIRE script**
   - Press `Ctrl + A` to select all
   - Press `Ctrl + C` to copy

3. **Execute in phpMyAdmin**
   - Open phpMyAdmin: http://localhost/phpmyadmin
   - Click the **SQL** tab at the top
   - Paste the script (`Ctrl + V`)
   - Scroll down and click **Go**
   - Wait for "Query executed successfully" message

4. **Verify creation**
   - Refresh left sidebar
   - Click on `starevents_db`
   - Verify 8 tables exist
   - Click "Browse" on Users table
   - Should show 9 rows (1 admin, 3 organizers, 5 customers)

---

### Step 4: Check Connection String

1. **Open appsettings.json**
   - Location: `StarEvents Pvt Ltd\StarEvents Pvt Ltd\appsettings.json`

2. **Verify connection string**
   
   **Default (No Password):**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;SslMode=none;"
   }
   ```

   **If you set a MySQL password:**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=YOUR_PASSWORD;SslMode=none;"
   }
   ```

3. **Common mistakes to avoid:**
   - ? `Database=starevents_db` (missing semicolon)
   - ? `Database=starevents_db;`
   - ? Extra spaces in password
   - ? Wrong port number
   - ? Database name typo

---

### Step 5: Test the Connection

**Method 1: Use Built-in Diagnostics Page**

1. Run the application (Press F5 in Visual Studio)
2. Navigate to: `https://localhost:XXXX/Home/Diagnostics`
3. Click **"Run Connection Test"**
4. View detailed results

**Method 2: Use Simple Status Page**

1. Navigate to: `https://localhost:XXXX/Home/DbStatus`
2. Check if connection is successful
3. View table count and user count

**Method 3: Check the Homepage**

1. Navigate to: `https://localhost:XXXX/`
2. If events display, database is connected ?
3. If error message appears, database NOT connected ?

---

## ?? Specific Error Solutions

### Error: "Unable to connect to any of the specified MySQL hosts"

**Cause:** MySQL service is not running

**Solution:**
1. Open XAMPP Control Panel
2. Click Start next to MySQL
3. Wait for green status
4. Test connection again

---

### Error: "Unknown database 'starevents_db'"

**Cause:** Database doesn't exist

**Solution:**
1. Open phpMyAdmin
2. Run the SQL script from `Database/StarEventsDB_Schema.sql`
3. Verify `starevents_db` appears in left sidebar

---

### Error: "Access denied for user 'root'@'localhost'"

**Cause:** MySQL has a password set, but connection string doesn't include it

**Solution:**
1. Open `appsettings.json`
2. Find: `Password=;`
3. Change to: `Password=YOUR_MYSQL_PASSWORD;`
4. Save file
5. Restart application (Stop and Press F5 again)

---

### Error: "Table 'starevents_db.Users' doesn't exist"

**Cause:** Database exists but tables weren't created

**Solution:**
1. Open phpMyAdmin
2. Select `starevents_db` from left sidebar
3. Go to SQL tab
4. Run the ENTIRE SQL script again
5. Make sure you copied ALL the content

---

## ?? Manual MySQL Connection Test

You can test MySQL directly using command line:

```cmd
cd C:\xampp\mysql\bin
mysql -u root -p
```

If prompted for password:
- **No password set**: Just press Enter
- **Password set**: Type your password

Then run:
```sql
SHOW DATABASES;
USE starevents_db;
SHOW TABLES;
SELECT COUNT(*) FROM Users;
```

Expected output:
- Database `starevents_db` should be listed
- 8 tables should be shown
- User count should be 9

---

## ?? Complete Checklist

Before running the application, verify:

- [ ] XAMPP is installed
- [ ] XAMPP Control Panel is open
- [ ] MySQL service is running (green)
- [ ] Port 3306 is not blocked
- [ ] phpMyAdmin is accessible (http://localhost/phpmyadmin)
- [ ] Database `starevents_db` exists
- [ ] All 8 tables are created
- [ ] Sample data is inserted (9 users, 10 events, etc.)
- [ ] Connection string is correct in `appsettings.json`
- [ ] Password in connection string matches MySQL password
- [ ] Application can be built without errors (Ctrl+Shift+B)

---

## ?? Quick Fix Commands

**Restart MySQL in XAMPP:**
1. Click Stop next to MySQL
2. Wait 3 seconds
3. Click Start
4. Wait for green status

**Reset Database (Start Fresh):**
```sql
-- Run this in phpMyAdmin SQL tab
DROP DATABASE IF EXISTS starevents_db;
-- Then run the entire StarEventsDB_Schema.sql script
```

---

## ?? Still Having Issues?

If none of the above works:

1. **Check Firewall**
   - Windows Firewall might be blocking port 3306
   - Temporarily disable firewall to test

2. **Check Antivirus**
   - Some antivirus software blocks MySQL
   - Add XAMPP to exceptions

3. **Verify MySQL Version**
   - Open Command Prompt
   - Run: `C:\xampp\mysql\bin\mysql --version`
   - Should be MySQL 8.x

4. **Check XAMPP Error Logs**
   - In XAMPP Control Panel
   - Click "Logs" next to MySQL
   - View error log for details

5. **Reinstall MySQL in XAMPP**
   - Stop MySQL
   - In XAMPP folder, rename mysql folder to mysql_old
   - Reinstall XAMPP
   - Re-run SQL script

---

## ? Success Indicators

When everything is working correctly, you should see:

1. **XAMPP**: MySQL running with green background
2. **phpMyAdmin**: `starevents_db` with 8 tables visible
3. **Diagnostics Page**: Green success message with database stats
4. **Homepage**: Featured events displayed
5. **Login**: Can log in with test credentials

---

## ?? Test Credentials (After Database Setup)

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

**Last Updated:** January 2025  
**Application:** StarEvents Pvt Ltd  
**Database:** MySQL 8.0 (XAMPP)
