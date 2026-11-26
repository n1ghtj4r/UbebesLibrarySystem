using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class frmMembers : Form
    {
        private int? selectedStudentId;

        public frmMembers()
        {
            InitializeComponent();
            LoadMembers();
        }

        private void LoadMembers() => DbHelper.LoadGrid(
            "SELECT student_id, student_name, sex, date_of_birth, department, contact_number FROM student_details WHERE student_name LIKE @search OR department LIKE @search OR contact_number LIKE @search ORDER BY student_name",
            dgvMembers, new Dictionary<string, object?> { ["@search"] = $"%{txtSearch.Text.Trim()}%" });

        private void btnSearch_Click(object? sender, EventArgs e) => LoadMembers();
        private void btnClear_Click(object? sender, EventArgs e) { ClearInputs(); txtSearch.Clear(); LoadMembers(); }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadMember(out var name, out var sex, out var department, out var contact)) return;
            if (RunCommand("INSERT INTO student_details (student_name, sex, date_of_birth, department, contact_number) VALUES (@name, @sex, @dob, @department, @contact)",
                ("@name", name), ("@sex", sex), ("@dob", dtpDateOfBirth.Value.Date), ("@department", department), ("@contact", contact))) FinishSave("Member added.");
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedStudentId is null) { ShowSelectMessage(); return; }
            if (!TryReadMember(out var name, out var sex, out var department, out var contact)) return;
            if (RunCommand("UPDATE student_details SET student_name=@name, sex=@sex, date_of_birth=@dob, department=@department, contact_number=@contact WHERE student_id=@id",
                ("@name", name), ("@sex", sex), ("@dob", dtpDateOfBirth.Value.Date), ("@department", department), ("@contact", contact), ("@id", selectedStudentId.Value))) FinishSave("Member updated.");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedStudentId is null) { ShowSelectMessage(); return; }
            if (MessageBox.Show("Delete the selected member?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (RunCommand("DELETE FROM student_details WHERE student_id=@id", ("@id", selectedStudentId.Value))) FinishSave("Member deleted.");
        }

        private bool TryReadMember(out string name, out string sex, out string department, out string contact)
        {
            name = txtName.Text.Trim(); sex = txtSex.Text.Trim(); department = txtDepartment.Text.Trim(); contact = txtContact.Text.Trim();
            if (name.Length == 0 || sex.Length == 0 || department.Length == 0 || contact.Length == 0 || dtpDateOfBirth.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Complete all member fields and enter a valid date of birth.", "Check member details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool RunCommand(string sql, params (string Name, object Value)[] values)
        {
            try
            {
                using var connection = DbHelper.GetConnection(); connection.Open();
                using var command = new MySqlCommand(sql, connection);
                foreach (var value in values) command.Parameters.AddWithValue(value.Name, value.Value);
                command.ExecuteNonQuery(); return true;
            }
            catch (MySqlException ex) { MessageBox.Show($"The member operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
        }

        private void dgvMembers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvMembers.Rows[e.RowIndex];
            selectedStudentId = Convert.ToInt32(row.Cells["student_id"].Value);
            txtName.Text = Convert.ToString(row.Cells["student_name"].Value) ?? string.Empty;
            txtSex.Text = Convert.ToString(row.Cells["sex"].Value) ?? string.Empty;
            dtpDateOfBirth.Value = Convert.ToDateTime(row.Cells["date_of_birth"].Value);
            txtDepartment.Text = Convert.ToString(row.Cells["department"].Value) ?? string.Empty;
            txtContact.Text = Convert.ToString(row.Cells["contact_number"].Value) ?? string.Empty;
        }

        private void FinishSave(string message) { MessageBox.Show(message, "Members", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearInputs(); LoadMembers(); }
        private void ClearInputs() { selectedStudentId = null; txtName.Clear(); txtSex.Clear(); dtpDateOfBirth.Value = DateTime.Today; txtDepartment.Clear(); txtContact.Clear(); }
        private static void ShowSelectMessage() => MessageBox.Show("Select a member in the list first.", "Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
