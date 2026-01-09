using MySql.Data.MySqlClient;

namespace StarEvents_Pvt_Ltd.Data
{
    /// <summary>
    /// Database Helper Class
    /// Demonstrates HIGH COHESION - only handles database operations
    /// Provides common database methods to reduce code duplication
    /// </summary>
    public class DatabaseHelper
    {
        private readonly string _connectionString;
        private readonly ILogger<DatabaseHelper>? _logger;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public DatabaseHelper(IConfiguration configuration, ILogger<DatabaseHelper> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
            _logger = logger;
        }

        // Get database connection
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        // Get connection string for debugging
        public string GetConnectionString()
        {
            return _connectionString;
        }

        // Test database connection with detailed error info
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Database connection test failed: {Message}", ex.Message);
                return false;
            }
        }

        // Test database connection and return detailed error
        public async Task<(bool success, string message)> TestConnectionWithDetailsAsync()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    _logger?.LogInformation("Attempting to connect to: {Server}", connection.DataSource);
                    await connection.OpenAsync();
                    
                    // Test if database exists
                    using (var cmd = new MySqlCommand("SELECT DATABASE()", connection))
                    {
                        var dbName = await cmd.ExecuteScalarAsync();
                        return (true, $"Successfully connected to database: {dbName}");
                    }
                }
            }
            catch (MySqlException ex)
            {
                string errorMessage = ex.Number switch
                {
                    0 => "Cannot connect to MySQL server. Make sure XAMPP MySQL is running.",
                    1042 => "Cannot connect to MySQL server. Check if MySQL service is started in XAMPP.",
                    1045 => "Access denied. Check your username and password in appsettings.json.",
                    1049 => $"Database 'starevents_db' does not exist. Please run the SQL script from Database/StarEventsDB_Schema.sql",
                    _ => $"MySQL Error {ex.Number}: {ex.Message}"
                };
                
                _logger?.LogError(ex, "MySQL Connection Error: {ErrorMessage}", errorMessage);
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected connection error: {Message}", ex.Message);
                return (false, $"Error: {ex.Message}");
            }
        }

        // Execute non-query (INSERT, UPDATE, DELETE)
        public async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object>? parameters = null)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }
                        return await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "ExecuteNonQueryAsync failed: {Query}", query);
                throw;
            }
        }

        // Execute scalar (returns single value)
        public async Task<object?> ExecuteScalarAsync(string query, Dictionary<string, object>? parameters = null)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }
                        return await cmd.ExecuteScalarAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "ExecuteScalarAsync failed: {Query}", query);
                throw;
            }
        }

        // Execute reader (returns multiple rows)
        public async Task<List<Dictionary<string, object>>> ExecuteReaderAsync(string query, Dictionary<string, object>? parameters = null)
        {
            var results = new List<Dictionary<string, object>>();

            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new Dictionary<string, object>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null! : reader.GetValue(i);
                                }
                                results.Add(row);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "ExecuteReaderAsync failed: {Query}", query);
                throw;
            }

            return results;
        }
    }
}
