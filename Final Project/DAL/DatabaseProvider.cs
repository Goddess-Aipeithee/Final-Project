using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace Final_Project.DAL
{
    /// <summary>
    /// DatabaseProvider handles all database connections and provides connection management
    /// </summary>
    public class DatabaseProvider
    {
        private static DatabaseProvider _instance;
        private static readonly object _lock = new object();
        private readonly string _connectionString;

        /// <summary>
        /// Private constructor for singleton pattern
        /// </summary>
        private DatabaseProvider()
        {
            // Try to get connection string from App.config, fallback to hardcoded for development
            _connectionString = ConfigurationManager.ConnectionStrings["LogimaConnection"]?.ConnectionString
                ?? "Server=localhost;Port=3306;Database=logima_db;User Id=root;Password=root;";
        }

        /// <summary>
        /// Get singleton instance of DatabaseProvider
        /// </summary>
        public static DatabaseProvider Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DatabaseProvider();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Get a new database connection
        /// </summary>
        public MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection connection = new MySqlConnection(_connectionString);
                return connection;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating database connection: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Test the database connection
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    bool isConnected = connection.State == ConnectionState.Open;
                    connection.Close();
                    return isConnected;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Connection test failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Execute a non-query command (INSERT, UPDATE, DELETE)
        /// </summary>
        public int ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing non-query: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Execute a query that returns a scalar value
        /// </summary>
        public object ExecuteScalar(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        return command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing scalar query: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Execute a query that returns a DataTable
        /// </summary>
        public DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                DataTable dataTable = new DataTable();
                using (MySqlConnection connection = GetConnection())
                {
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
                return dataTable;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing query: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get the last inserted ID
        /// </summary>
        public int GetLastInsertedId()
        {
            try
            {
                object result = ExecuteScalar("SELECT LAST_INSERT_ID();");
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting last inserted ID: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Begin a database transaction
        /// </summary>
        public MySqlTransaction BeginTransaction(MySqlConnection connection)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            return connection.BeginTransaction();
        }

        /// <summary>
        /// Set the connection string (for testing or configuration purposes)
        /// </summary>
        public void SetConnectionString(string connectionString)
        {
            // This would require refactoring to allow dynamic connection string changes
            // For now, connection string is set at initialization
            Console.WriteLine("Note: Connection string is set at initialization. Restart application to use new connection string.");
        }
    }
}
