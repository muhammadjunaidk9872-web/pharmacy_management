using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Pharmacy_Management_System.DAL
{
    public static class DBConnection
    {
        private static string myconnstr = "Server=localhost;Database=pharmacydb;Uid=root;Pwd=willywonkafans123$$$E;";

        public static MySqlConnection GetConnection()
        {
            try
            {
                return new MySqlConnection(myconnstr);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
