using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;

namespace LibraryManagementSystem
{
    public static class DBHelper
    {
        private static string connectionString =
            "Server=localhost;Port=3306;Database=LibraryDB;Uid=root;Pwd=Hassan@2026;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var con = GetConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}