namespace UbebesLibrarySystem
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
            lblWelcome.Text = $"Library system  |  Signed in as {DbHelper.CurrentUserRole}";
            CenterDashboard(this, EventArgs.Empty);
            LoadDashboardStats();
            Shown += (_, _) => LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            try
            {
                using var connection = DbHelper.GetConnection();
                connection.Open();

                lblBooks.Text = GetCount(connection, "SELECT COUNT(*) FROM tblbooks").ToString();
                lblMembers.Text = GetCount(connection, "SELECT COUNT(*) FROM student_details").ToString();
                lblIssued.Text = GetCount(connection, "SELECT COUNT(*) FROM borrower_details WHERE issue_status='Issued'").ToString();
                lblFines.Text = GetCount(connection, "SELECT COUNT(*) FROM tblreturn WHERE fine_status='Unpaid'").ToString();
            }
            catch (MySqlConnector.MySqlException ex)
            {
                MessageBox.Show($"Could not load dashboard data. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static long GetCount(MySqlConnector.MySqlConnection connection, string query)
        {
            using var command = new MySqlConnector.MySqlCommand(query, connection);
            return Convert.ToInt64(command.ExecuteScalar() ?? 0);
        }

        private void OpenBooks(object? sender, EventArgs e) => OpenChild(new frmBooks());
        private void OpenMembers(object? sender, EventArgs e) => OpenChild(new frmMembers());
        private void OpenUsers(object? sender, EventArgs e) => OpenChild(new frmUsers());
        private void OpenBorrow(object? sender, EventArgs e) => OpenChild(new frmBorrow());
        private void OpenReturn(object? sender, EventArgs e) => OpenChild(new frmReturn());
        private void OpenPayments(object? sender, EventArgs e) => OpenChild(new frmPayments());
        private void OpenReports(object? sender, EventArgs e) => OpenChild(new frmReports());

        private void OpenChild(Form form)
        {
            using (form)
                form.ShowDialog(this);
            LoadDashboardStats();
        }
    }
}
