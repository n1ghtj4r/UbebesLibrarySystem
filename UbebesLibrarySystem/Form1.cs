using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Enter both your username and password.", "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var connection = DbHelper.GetConnection();
                connection.Open();
                using var command = new MySqlCommand(
                    "SELECT user_id, role FROM tblusers WHERE username = @username AND password = @password LIMIT 1", connection);
                command.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                command.Parameters.AddWithValue("@password", txtPassword.Text);
                using var reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("The username or password is incorrect.", "Sign in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                DbHelper.CurrentUserId = Convert.ToInt32(reader["user_id"]);
                DbHelper.CurrentUserRole = Convert.ToString(reader["role"]) ?? string.Empty;
                reader.Close();
                connection.Close();
                Hide();
                using (var menu = new frmMainMenu())
                    menu.ShowDialog(this);
                Show();
                txtPassword.Clear();
                txtUsername.Focus();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Could not sign in because the database operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
