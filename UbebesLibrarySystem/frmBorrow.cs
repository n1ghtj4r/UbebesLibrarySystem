using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class frmBorrow : Form
    {
        public frmBorrow() { InitializeComponent(); dtpFrom.Value = DateTime.Today; dtpTo.Value = DateTime.Today.AddDays(14); LoadChoices(); LoadIssued(); }

        private void LoadChoices()
        {
            try
            {
                using var connection = DbHelper.GetConnection(); connection.Open();
                using var members = new MySqlDataAdapter("SELECT student_id, student_name FROM student_details ORDER BY student_name", connection);
                var memberTable = new System.Data.DataTable(); members.Fill(memberTable); cmbStudent.DataSource = memberTable; cmbStudent.DisplayMember = "student_name"; cmbStudent.ValueMember = "student_id";
                using var books = new MySqlDataAdapter("SELECT book_id, CONCAT(bktitle, ' (available: ', no_of_copies_current, ')') AS display_title FROM tblbooks WHERE no_of_copies_current > 0 ORDER BY bktitle", connection);
                var bookTable = new System.Data.DataTable(); books.Fill(bookTable); cmbBook.DataSource = bookTable; cmbBook.DisplayMember = "display_title"; cmbBook.ValueMember = "book_id";
            }
            catch (MySqlException ex) { MessageBox.Show($"Could not load members and books. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadIssued() => DbHelper.LoadGrid("SELECT student_id, book_id, copies_borrowed, borrowed_from_date, borrowed_to_date, issue_status, issued_by FROM borrower_details WHERE issue_status='Issued' ORDER BY borrowed_to_date", dgvIssued);

        private void btnIssue_Click(object? sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue is null || cmbBook.SelectedValue is null || !int.TryParse(txtCopies.Text, out var copies) || copies < 1 || dtpTo.Value.Date < dtpFrom.Value.Date)
            { MessageBox.Show("Select a member and available book, enter a positive number of copies, and choose a due date on or after the issue date.", "Check issue details", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            using var connection = DbHelper.GetConnection();
            try
            {
                connection.Open(); using var transaction = connection.BeginTransaction();
                using (var check = new MySqlCommand("SELECT no_of_copies_current FROM tblbooks WHERE book_id=@book FOR UPDATE", connection, transaction))
                {
                    check.Parameters.AddWithValue("@book", Convert.ToInt32(cmbBook.SelectedValue)); var available = Convert.ToInt32(check.ExecuteScalar() ?? 0);
                    if (available < copies) { transaction.Rollback(); MessageBox.Show($"Only {available} copies are available.", "Not enough copies", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                }
                using (var insert = new MySqlCommand("INSERT INTO borrower_details (student_id, book_id, copies_borrowed, borrowed_from_date, borrowed_to_date, issue_status, issued_by) VALUES (@student, @book, @copies, @from, @to, 'Issued', @user)", connection, transaction))
                {
                    insert.Parameters.AddWithValue("@student", Convert.ToInt32(cmbStudent.SelectedValue)); insert.Parameters.AddWithValue("@book", Convert.ToInt32(cmbBook.SelectedValue)); insert.Parameters.AddWithValue("@copies", copies); insert.Parameters.AddWithValue("@from", dtpFrom.Value.Date); insert.Parameters.AddWithValue("@to", dtpTo.Value.Date); insert.Parameters.AddWithValue("@user", DbHelper.CurrentUserId); insert.ExecuteNonQuery();
                }
                using (var update = new MySqlCommand("UPDATE tblbooks SET no_of_copies_current=no_of_copies_current-@copies WHERE book_id=@book", connection, transaction))
                { update.Parameters.AddWithValue("@copies", copies); update.Parameters.AddWithValue("@book", Convert.ToInt32(cmbBook.SelectedValue)); update.ExecuteNonQuery(); }
                transaction.Commit(); MessageBox.Show("Book issued successfully.", "Borrow", MessageBoxButtons.OK, MessageBoxIcon.Information); txtCopies.Clear(); LoadChoices(); LoadIssued();
            }
            catch (MySqlException ex) { MessageBox.Show($"The issue operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnRefresh_Click(object? sender, EventArgs e) { LoadChoices(); LoadIssued(); }
    }
}
