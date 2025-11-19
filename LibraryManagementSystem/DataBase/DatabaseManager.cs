using System;
using System.Configuration;
using System.Data.SqlClient;

namespace LibraryManagementSystem.Database
{
    public class DatabaseManager
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}