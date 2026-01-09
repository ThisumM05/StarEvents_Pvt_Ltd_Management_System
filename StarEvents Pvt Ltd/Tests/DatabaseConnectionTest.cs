using MySql.Data.MySqlClient;
using System;
using System.Threading.Tasks;

namespace StarEvents_Pvt_Ltd.Tests
{
    /// <summary>
    /// Database Connection Test Tool
    /// Run this to verify your MySQL connection and retrieve events
    /// </summary>
    class DatabaseConnectionTest
    {
        private static string connectionString = "Server=localhost;Port=3306;Database=starevents_db;User=root;Password=;";

        static async Task Main(string[] args)
        {
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.WriteLine("?     StarEvents Database Connection Test                   ?");
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.WriteLine();

            // Test 1: Check MySQL Connection
            await TestMySQLConnection();

            // Test 2: Check Database Exists
            await TestDatabaseExists();

            // Test 3: Check Tables Exist
            await TestTablesExist();

            // Test 4: Retrieve Events
            await RetrieveEvents();

            // Test 5: Retrieve Users
            await RetrieveUsers();

            Console.WriteLine("\n??????????????????????????????????????????????????????????????");
            Console.WriteLine("?     Press any key to exit...                              ?");
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.ReadKey();
        }

        static async Task TestMySQLConnection()
        {
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.WriteLine("? TEST 1: MySQL Server Connection                           ?");
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("? SUCCESS: Connected to MySQL Server");
                    Console.ResetColor();
                    Console.WriteLine($"  Server: {connection.ServerVersion}");
                    Console.WriteLine($"  Host: {connection.DataSource}");
                    Console.WriteLine($"  Database: {connection.Database}");
                }
            }
            catch (MySqlException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("? FAILED: Cannot connect to MySQL Server");
                Console.ResetColor();
                Console.WriteLine($"  Error Code: {ex.Number}");
                Console.WriteLine($"  Message: {ex.Message}");
                
                Console.WriteLine("\n  Troubleshooting:");
                switch (ex.Number)
                {
                    case 0:
                        Console.WriteLine("  ? MySQL service is not running in XAMPP");
                        Console.WriteLine("  ? Open XAMPP and click 'Start' next to MySQL");
                        break;
                    case 1042:
                        Console.WriteLine("  ? Cannot connect to localhost:3306");
                        Console.WriteLine("  ? Verify MySQL is running in XAMPP Control Panel");
                        break;
                    case 1045:
                        Console.WriteLine("  ? Access denied - check username/password");
                        Console.WriteLine("  ? Update connection string if you set a password");
                        break;
                    case 1049:
                        Console.WriteLine("  ? Database 'starevents_db' doesn't exist");
                        Console.WriteLine("  ? Run the SQL script from Database/StarEventsDB_Schema.sql");
                        break;
                }
            }
            Console.WriteLine();
        }

        static async Task TestDatabaseExists()
        {
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.WriteLine("? TEST 2: Database Exists                                    ?");
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    
                    var cmd = new MySqlCommand("SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = 'starevents_db'", connection);
                    var result = await cmd.ExecuteScalarAsync();
                    
                    if (result != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("? SUCCESS: Database 'starevents_db' exists");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("? FAILED: Database 'starevents_db' not found");
                        Console.ResetColor();
                        Console.WriteLine("  ? Run Database/StarEventsDB_Schema.sql in phpMyAdmin");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"? ERROR: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        static async Task TestTablesExist()
        {
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.WriteLine("? TEST 3: Database Tables                                    ?");
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    
                    var cmd = new MySqlCommand(@"
                        SELECT TABLE_NAME 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_SCHEMA = 'starevents_db'
                        ORDER BY TABLE_NAME", connection);
                    
                    var reader = await cmd.ExecuteReaderAsync();
                    var tables = new System.Collections.Generic.List<string>();
                    
                    while (await reader.ReadAsync())
                    {
                        tables.Add(reader.GetString(0));
                    }
                    
                    reader.Close();
                    
                    string[] expectedTables = { "Admins", "Customers", "Discounts", "Events", "Organizers", "Payments", "Tickets", "Users" };
                    
                    if (tables.Count == 8)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"? SUCCESS: Found all {tables.Count} tables");
                        Console.ResetColor();
                        foreach (var table in tables)
                        {
                            Console.WriteLine($"  ? {table}");
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"? WARNING: Found {tables.Count} tables (expected 8)");
                        Console.ResetColor();
                        
                        foreach (var table in tables)
                        {
                            Console.WriteLine($"  ? {table}");
                        }
                        
                        Console.WriteLine("\n  Missing tables:");
                        foreach (var expected in expectedTables)
                        {
                            if (!tables.Contains(expected))
                            {
                                Console.WriteLine($"  ? {expected}");
                            }
                        }
                        Console.WriteLine("\n  ? Re-run the entire SQL script from Database/StarEventsDB_Schema.sql");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"? ERROR: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        static async Task RetrieveEvents()
        {
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.WriteLine("? TEST 4: Retrieve Events from Database                     ?");
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    
                    var cmd = new MySqlCommand("SELECT COUNT(*) FROM Events", connection);
                    var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"? SUCCESS: Found {count} events in database");
                    Console.ResetColor();
                    Console.WriteLine();
                    
                    if (count > 0)
                    {
                        cmd = new MySqlCommand(@"
                            SELECT EventId, EventName, Category, EventDate, City, TicketPrice, AvailableSeats, TotalSeats 
                            FROM Events 
                            WHERE IsActive = 1 
                            ORDER BY EventDate 
                            LIMIT 5", connection);
                        
                        var reader = await cmd.ExecuteReaderAsync();
                        
                        Console.WriteLine("  Upcoming Events:");
                        Console.WriteLine("  " + new string('?', 56));
                        Console.WriteLine($"  {"ID",-4} {"Event Name",-30} {"Date",-12} {"Seats",-8}");
                        Console.WriteLine("  " + new string('?', 56));
                        
                        while (await reader.ReadAsync())
                        {
                            var id = reader.GetInt32(0);
                            var name = reader.GetString(1);
                            var category = reader.GetString(2);
                            var date = reader.GetDateTime(3);
                            var city = reader.GetString(4);
                            var price = reader.GetDecimal(5);
                            var available = reader.GetInt32(6);
                            var total = reader.GetInt32(7);
                            
                            if (name.Length > 28) name = name.Substring(0, 25) + "...";
                            
                            Console.WriteLine($"  {id,-4} {name,-30} {date:dd-MMM-yyyy} {available}/{total}");
                            Console.WriteLine($"       Category: {category,-15} City: {city,-15} Price: LKR {price:N2}");
                            Console.WriteLine();
                        }
                        
                        reader.Close();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("  ? No events found - sample data may not be inserted");
                        Console.ResetColor();
                        Console.WriteLine("  ? Re-run the SQL script to insert sample data");
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"? FAILED: {ex.Message}");
                Console.ResetColor();
                
                if (ex.Number == 1146)
                {
                    Console.WriteLine("  ? Table 'Events' doesn't exist");
                    Console.WriteLine("  ? Run Database/StarEventsDB_Schema.sql in phpMyAdmin");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"? ERROR: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        static async Task RetrieveUsers()
        {
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            Console.WriteLine("? TEST 5: Retrieve Users from Database                      ?");
            Console.WriteLine("??????????????????????????????????????????????????????????????");
            
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    
                    var cmd = new MySqlCommand(@"
                        SELECT UserType, COUNT(*) as Count 
                        FROM Users 
                        GROUP BY UserType", connection);
                    
                    var reader = await cmd.ExecuteReaderAsync();
                    
                    Console.WriteLine("  User Statistics:");
                    Console.WriteLine("  " + new string('?', 30));
                    
                    int totalUsers = 0;
                    while (await reader.ReadAsync())
                    {
                        var userType = reader.GetString(0);
                        var count = reader.GetInt32(1);
                        totalUsers += count;
                        
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write($"  {userType,-15}: ");
                        Console.ResetColor();
                        Console.WriteLine($"{count} user(s)");
                    }
                    
                    Console.WriteLine("  " + new string('?', 30));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  Total Users: {totalUsers}");
                    Console.ResetColor();
                    
                    reader.Close();
                    
                    if (totalUsers == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n  ? No users found - sample data not inserted");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n  ? Sample data exists!");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"? ERROR: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine();
        }
    }
}
