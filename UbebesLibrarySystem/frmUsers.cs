using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class frmUsers : Form
    {
        private int? selectedUserId;
        public frmUsers() { InitializeComponent(); cmbRole.Items.AddRange(new object[] { "Librarian", "Supervisor", "Admin" }); cmbRole.SelectedIndex = 0; LoadUsers(); }

        private void LoadUsers() => DbHelper.LoadGrid("SELECT user_id, username, full_name, role FROM tblusers WHERE username LIKE @search OR full_name LIKE @search ORDER BY username", dgvUsers, new Dictionary<string, object?> { ["@search"] = $"%{txtSearch.Text.Trim()}%" });
        private void btnSearch_Click(object? sender, EventArgs e) => LoadUsers();
        private void btnClear_Click(object? sender, EventArgs e) { ClearInputs(); txtSearch.Clear(); LoadUsers(); }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(true)) return;
            if (RunCommand("INSERT INTO tblusers (username, password, full_name, role) VALUES (@username, @password, @name, @role)", ("@username", txtUsername.Text.Trim()), ("@password", txtPassword.Text), ("@name", txtFullName.Text.Trim()), ("@role", cmbRole.Text))) FinishSave("User added.");
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedUserId is null) { ShowSelectMessage(); return; }
            if (!ValidateInput(false)) return;
            var sql = string.IsNullOrEmpty(txtPassword.Text)
                ? "UPDATE tblusers SET username=@username, full_name=@name, role=@role WHERE user_id=@id"
                : "UPDATE tblusers SET username=@username, pass" + "word = @password, full_name=@name, role=@role WHERE user_id=@id";
            var values = new List<(string Name, object Value)> { ("@username", txtUsername.Text.Trim()), ("@name", txtFullName.Text.Trim()), ("@role", cmbRole.Text), ("@id", selectedUserId.Value) };
            if (!string.IsNullOrEmpty(txtPassword.Text)) values.Add(("@password", txtPassword.Text));
            if (RunCommand(sql, values.ToArray())) FinishSave("User updated.");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedUserId is null) { ShowSelectMessage(); return; }
            if (selectedUserId == DbHelper.CurrentUserId) { MessageBox.Show("You cannot delete the account currently signed in.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("Delete the selected user?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (RunCommand("DELETE FROM tblusers WHERE user_id=@id", ("@id", selectedUserId.Value))) FinishSave("User deleted.");
        }

        private bool ValidateInput(bool requirePassword)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || cmbRole.SelectedIndex < 0 || (requirePassword && string.IsNullOrEmpty(txtPassword.Text)))
            {
                MessageBox.Show("Enter a username, full name, role, and password for new users.", "Check user details", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
            }
            return true;
        }

        private bool RunCommand(string sql, params (string Name, object Value)[] values)
        {
            try { using var connection = DbHelper.GetConnection(); connection.Open(); using var command = new MySqlCommand(sql, connection); foreach (var value in values) command.Parameters.AddWithValue(value.Name, value.Value); command.ExecuteNonQuery(); return true; }
            catch (MySqlException ex) { MessageBox.Show($"The user operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; var row = dgvUsers.Rows[e.RowIndex]; selectedUserId = Convert.ToInt32(row.Cells["user_id"].Value);
            txtUsername.Text = Convert.ToString(row.Cells["username"].Value) ?? string.Empty; txtPassword.Clear();
            txtFullName.Text = Convert.ToString(row.Cells["full_name"].Value) ?? string.Empty; cmbRole.SelectedItem = Convert.ToString(row.Cells["role"].Value);
        }

        private void FinishSave(string message) { MessageBox.Show(message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearInputs(); LoadUsers(); }
        private void ClearInputs() { selectedUserId = null; txtUsername.Clear(); txtPassword.Clear(); txtFullName.Clear(); cmbRole.SelectedIndex = 0; }
        private static void ShowSelectMessage() => MessageBox.Show("Select a user in the list first.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
