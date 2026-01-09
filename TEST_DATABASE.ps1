# StarEvents Database Connection Test (PowerShell)
# This script tests MySQL connection and retrieves events

Write-Host "================================================================" -ForegroundColor Cyan
Write-Host "     StarEvents Database Connection Test (PowerShell)" -ForegroundColor Cyan
Write-Host "================================================================" -ForegroundColor Cyan
Write-Host ""

# Connection details
$server = "localhost"
$port = "3306"
$database = "starevents_db"
$uid = "root"
$pwd = ""

$connectionString = "Server=$server;Port=$port;Database=$database;Uid=$uid;Pwd=$pwd;"

Write-Host "Connection String: $connectionString" -ForegroundColor Yellow
Write-Host ""

# Load MySQL .NET Connector
$mysqlDllPath = "StarEvents Pvt Ltd\bin\Debug\net8.0\MySql.Data.dll"

if (Test-Path $mysqlDllPath) {
    Add-Type -Path $mysqlDllPath
    Write-Host "? MySQL.Data.dll loaded successfully" -ForegroundColor Green
} else {
    Write-Host "? ERROR: MySQL.Data.dll not found at: $mysqlDllPath" -ForegroundColor Red
    Write-Host "  ? Build the project first (Ctrl+Shift+B in Visual Studio)" -ForegroundColor Yellow
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit
}

Write-Host ""

# Test 1: MySQL Connection
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White
Write-Host "? TEST 1: MySQL Server Connection                           ?" -ForegroundColor White
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White

try {
    $connection = New-Object MySql.Data.MySqlClient.MySqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()
    
    Write-Host "? SUCCESS: Connected to MySQL Server" -ForegroundColor Green
    Write-Host "  Server Version: $($connection.ServerVersion)" -ForegroundColor Gray
    Write-Host "  Host: $($connection.DataSource)" -ForegroundColor Gray
    Write-Host "  Database: $($connection.Database)" -ForegroundColor Gray
    
    $connection.Close()
} catch {
    Write-Host "? FAILED: Cannot connect to MySQL Server" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting:" -ForegroundColor Yellow
    Write-Host "  1. Open XAMPP Control Panel" -ForegroundColor White
    Write-Host "  2. Make sure MySQL is running (green background)" -ForegroundColor White
    Write-Host "  3. Try clicking 'Stop' then 'Start' for MySQL" -ForegroundColor White
    Write-Host "  4. If port 3306 is in use, change to 3307 in XAMPP config" -ForegroundColor White
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit
}

Write-Host ""

# Test 2: Database Exists
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White
Write-Host "? TEST 2: Check if Database Exists                          ?" -ForegroundColor White
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White

try {
    $connection = New-Object MySql.Data.MySqlClient.MySqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()
    
    $cmd = $connection.CreateCommand()
    $cmd.CommandText = "SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = 'starevents_db'"
    $result = $cmd.ExecuteScalar()
    
    if ($result) {
        Write-Host "? SUCCESS: Database 'starevents_db' exists" -ForegroundColor Green
    } else {
        Write-Host "? FAILED: Database 'starevents_db' not found" -ForegroundColor Red
        Write-Host "  ? Run Database/StarEventsDB_Schema.sql in phpMyAdmin" -ForegroundColor Yellow
    }
    
    $connection.Close()
} catch {
    Write-Host "? ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""

# Test 3: Check Tables
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White
Write-Host "? TEST 3: Check Database Tables                             ?" -ForegroundColor White
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White

try {
    $connection = New-Object MySql.Data.MySqlClient.MySqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()
    
    $cmd = $connection.CreateCommand()
    $cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'starevents_db'"
    $tableCount = $cmd.ExecuteScalar()
    
    if ($tableCount -eq 8) {
        Write-Host "? SUCCESS: Found all 8 tables" -ForegroundColor Green
    } elseif ($tableCount -gt 0) {
        Write-Host "? WARNING: Found $tableCount tables (expected 8)" -ForegroundColor Yellow
        Write-Host "  ? Some tables might be missing" -ForegroundColor Yellow
    } else {
        Write-Host "? FAILED: No tables found" -ForegroundColor Red
        Write-Host "  ? Run Database/StarEventsDB_Schema.sql in phpMyAdmin" -ForegroundColor Yellow
    }
    
    $connection.Close()
} catch {
    Write-Host "? ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""

# Test 4: Retrieve Events
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White
Write-Host "? TEST 4: Retrieve Events from Database                     ?" -ForegroundColor White
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White

try {
    $connection = New-Object MySql.Data.MySqlClient.MySqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()
    
    # Count events
    $cmd = $connection.CreateCommand()
    $cmd.CommandText = "SELECT COUNT(*) FROM Events"
    $eventCount = $cmd.ExecuteScalar()
    
    Write-Host "? Found $eventCount events in database" -ForegroundColor Green
    Write-Host ""
    
    if ($eventCount -gt 0) {
        # Get events
        $cmd.CommandText = @"
SELECT EventId, EventName, Category, EventDate, City, TicketPrice, AvailableSeats, TotalSeats 
FROM Events 
WHERE IsActive = 1 
ORDER BY EventDate 
LIMIT 5
"@
        
        $reader = $cmd.ExecuteReader()
        
        Write-Host "  Upcoming Events:" -ForegroundColor Cyan
        Write-Host ("  " + ("-" * 70)) -ForegroundColor Gray
        Write-Host ("  {0,-4} {1,-35} {2,-12} {3}" -f "ID", "Event Name", "Date", "Seats") -ForegroundColor White
        Write-Host ("  " + ("-" * 70)) -ForegroundColor Gray
        
        while ($reader.Read()) {
            $id = $reader["EventId"]
            $name = $reader["EventName"]
            $category = $reader["Category"]
            $date = $reader["EventDate"]
            $city = $reader["City"]
            $price = $reader["TicketPrice"]
            $available = $reader["AvailableSeats"]
            $total = $reader["TotalSeats"]
            
            if ($name.Length -gt 33) { $name = $name.Substring(0, 30) + "..." }
            
            $dateStr = ([DateTime]$date).ToString("dd-MMM-yyyy")
            $seats = "$available/$total"
            
            Write-Host ("  {0,-4} {1,-35} {2,-12} {3}" -f $id, $name, $dateStr, $seats) -ForegroundColor White
            Write-Host ("       Category: {0,-15} City: {1,-15} Price: LKR {2:N2}" -f $category, $city, $price) -ForegroundColor Gray
            Write-Host ""
        }
        
        $reader.Close()
    } else {
        Write-Host "  ? No events found - sample data may not be inserted" -ForegroundColor Yellow
        Write-Host "  ? Re-run the SQL script to insert sample data" -ForegroundColor Yellow
    }
    
    $connection.Close()
} catch {
    Write-Host "? ERROR: $($_.Exception.Message)" -ForegroundColor Red
    
    if ($_.Exception.Message -like "*doesn't exist*") {
        Write-Host "  ? Table 'Events' doesn't exist" -ForegroundColor Yellow
        Write-Host "  ? Run Database/StarEventsDB_Schema.sql in phpMyAdmin" -ForegroundColor Yellow
    }
}

Write-Host ""

# Test 5: User Statistics
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White
Write-Host "? TEST 5: User Statistics                                    ?" -ForegroundColor White
Write-Host "??????????????????????????????????????????????????????????????" -ForegroundColor White

try {
    $connection = New-Object MySql.Data.MySqlClient.MySqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()
    
    $cmd = $connection.CreateCommand()
    $cmd.CommandText = "SELECT UserType, COUNT(*) as Count FROM Users GROUP BY UserType"
    $reader = $cmd.ExecuteReader()
    
    Write-Host "  User Statistics:" -ForegroundColor Cyan
    Write-Host ("  " + ("-" * 30)) -ForegroundColor Gray
    
    $totalUsers = 0
    while ($reader.Read()) {
        $userType = $reader["UserType"]
        $count = $reader["Count"]
        $totalUsers += $count
        
        Write-Host ("  {0,-15}: {1} user(s)" -f $userType, $count) -ForegroundColor White
    }
    
    $reader.Close()
    Write-Host ("  " + ("-" * 30)) -ForegroundColor Gray
    Write-Host "  Total Users: $totalUsers" -ForegroundColor Green
    
    $connection.Close()
} catch {
    Write-Host "? ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "================================================================" -ForegroundColor Cyan
Write-Host "     Test Complete!" -ForegroundColor Cyan
Write-Host "================================================================" -ForegroundColor Cyan
Write-Host ""

# Summary
Write-Host "SUMMARY:" -ForegroundColor Yellow
Write-Host "  If all tests passed, your database is connected correctly!" -ForegroundColor White
Write-Host "  You can now run the application (Press F5 in Visual Studio)" -ForegroundColor White
Write-Host ""
Write-Host "  Test Credentials:" -ForegroundColor Cyan
Write-Host "    Admin:     admin@starevents.lk / admin123" -ForegroundColor Gray
Write-Host "    Organizer: nimal@eventpro.lk / organizer123" -ForegroundColor Gray
Write-Host "    Customer:  sunil@email.com / customer123" -ForegroundColor Gray
Write-Host ""

Read-Host "Press Enter to exit"
