using System.Configuration;
using System.Data.SqlClient;

namespace StoreInventorySystem.Data
{
    /// <summary>
    /// Central place for the database connection (ADO.NET).
    /// The connection string is read from App.config so it can be changed without recompiling.
    /// </summary>
    public static class DbHelper
    {
        private const string ConnectionName = "ProjectDB";

        // Used only if App.config does not contain the connection string.
        private const string DefaultConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];
                return settings != null ? settings.ConnectionString : DefaultConnectionString;
            }
        }

        /// <summary>Creates a NEW (closed) SqlConnection. Always use it inside a using block.</summary>
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>Tries to open the connection. Returns false and the error message if it fails.</summary>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqlConnection connection = CreateConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                errorMessage = ex.Message;
                return false;
            }
            catch (System.ArgumentException ex) // invalid connection string format
            {
                errorMessage = "Invalid connection string: " + ex.Message;
                return false;
            }
        }
    }
}
