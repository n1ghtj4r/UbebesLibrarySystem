using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace UbebesLibrarySystem
{
    public static class DbHelper
    {
        public static string connString = "server=127.0.0.1;port=3306;userid=root;password=123456;database=ubebes_library_db;";
        public static int CurrentUserId { get; set; }
        public static string CurrentUserRole { get; set; } = string.Empty;

        public static MySqlConnection GetConnection() => new MySqlConnection(connString);

        public static void LoadGrid(string query, DataGridView grid, Dictionary<string, object?>? parameters = null)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                using var command = new MySqlCommand(query, connection);
                AddParameters(command, parameters);
                var table = new DataTable();
                using var adapter = new MySqlDataAdapter(command);
                adapter.Fill(table);
                grid.DataSource = table;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Could not load data from the database. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static bool ExecuteQuery(string query, Dictionary<string, object?>? parameters = null)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                using var command = new MySqlCommand(query, connection);
                AddParameters(command, parameters);
                command.ExecuteNonQuery();
                return true;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"The database operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static object? GetScalarValue(string query, Dictionary<string, object?>? parameters = null)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = new MySqlCommand(query, connection);
            AddParameters(command, parameters);
            return command.ExecuteScalar();
        }

        public static string GenerateNextReceiptNo()
        {
            object? lastId = GetScalarValue("SELECT IFNULL(MAX(payment_id), 0) + 1 FROM tblpayments");
            int nextNum = Convert.ToInt32(lastId ?? 1);
            return $"OR-{DateTime.Now.Year}-{nextNum:D4}";
        }

        private static void AddParameters(MySqlCommand command, Dictionary<string, object?>? parameters)
        {
            if (parameters is null)
                return;

            foreach (var parameter in parameters)
                command.Parameters.AddWithValue(parameter.Key, parameter.Value ?? DBNull.Value);
        }
    }
}