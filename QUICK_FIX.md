# ?? Database Connection - Quick Reference

## Test URLs (Run these in your browser)

```
https://localhost:PORT/Home/Diagnostics    ? Full diagnostics with step-by-step guide
https://localhost:PORT/Home/DbStatus       ? Quick visual status check
https://localhost:PORT/Home/TestConnection ? JSON API test with details
```

Replace `PORT` with your actual port number (shown when app runs).

---

## Quick Checklist

### 1. XAMPP MySQL Running?
- Open XAMPP Control Panel
- MySQL should have **GREEN background**
- Click Start if it's not running

### 2. Database Created?
- Open: http://localhost/phpmyadmin
- Look for `starevents_db` in left sidebar
- Should have 8 tables

### 3. Connection String Correct?
**File:** `StarEvents Pvt Ltd\appsettings.json`

**Default (no password):**
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;SslMode=none;"
```

**With password:**
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=YOURPASSWORD;SslMode=none;"
```

---

## Common Fixes

| Problem | Quick Fix |
|---------|-----------|
| MySQL won't start | Change port to 3307 in XAMPP config |
| Database not found | Run `Database/StarEventsDB_Schema.sql` in phpMyAdmin |
| Access denied | Add your MySQL password to connection string |
| Tables not found | Re-run entire SQL script |
| Port blocked | Disable firewall temporarily to test |

---

## Test Command (phpMyAdmin SQL)

```sql
-- Verify everything works
SELECT 
    (SELECT COUNT(*) FROM Users) as Users,
    (SELECT COUNT(*) FROM Events) as Events,
    (SELECT COUNT(*) FROM Tickets) as Tickets;
```

Expected: **Users: 9, Events: 10, Tickets: 5**

---

## Success Check

? XAMPP MySQL = Green  
? http://localhost/phpmyadmin opens  
? `starevents_db` visible with 8 tables  
? `/Home/Diagnostics` shows success  
? Homepage shows events  

If ALL above pass ? **Database Connected!** ??

---

## Still Not Working?

1. Stop Visual Studio (close completely)
2. Stop MySQL in XAMPP
3. Start MySQL in XAMPP (wait for green)
4. Open phpMyAdmin and verify database exists
5. Restart Visual Studio and press F5

---

**Need More Help?** See `TROUBLESHOOTING.md` for detailed solutions
