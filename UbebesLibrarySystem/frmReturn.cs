using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class frmReturn : Form
    {
        public frmReturn()
        {
            InitializeComponent();
            btnWaiveFine.Visible = string.Equals(DbHelper.CurrentUserRole, "Supervisor", StringComparison.OrdinalIgnoreCase);
            LoadIssued(); LoadReturns();
        }

        private void LoadIssued() => DbHelper.LoadGrid("SELECT borrower_id, student_id, book_id, copies_borrowed, borrowed_from_date, borrowed_to_date FROM borrower_details WHERE issue_status = 'Issued' ORDER BY borrowed_to_date", dgvIssued);
        private void LoadReturns() => DbHelper.LoadGrid("SELECT return_id, student_id, book_id, return_date, penalty_amount, fine_status, waived_by FROM tblreturn ORDER BY return_date DESC", dgvReturns);
        private void btnRefresh_Click(object? sender, EventArgs e) { LoadIssued(); LoadReturns(); }

        private void btnReturn_Click(object? sender, EventArgs e) => ProcessSelectedLoan(false);
        private void btnLost_Click(object? sender, EventArgs e) => ProcessSelectedLoan(true);

        private void ProcessSelectedLoan(bool lost)
        {
            if (dgvIssued.CurrentRow is null) { MessageBox.Show("Select an issued loan first.", "Returns", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var row = dgvIssued.CurrentRow;
            var borrowerId = Convert.ToInt32(row.Cells["borrower_id"].Value);
            var studentId = Convert.ToInt32(row.Cells["student_id"].Value);
            var bookId = Convert.ToInt32(row.Cells["book_id"].Value);
            var copies = Convert.ToInt32(row.Cells["copies_borrowed"].Value);
            var borrowedFrom = Convert.ToDateTime(row.Cells["borrowed_from_date"].Value).Date;
            var dueDate = Convert.ToDateTime(row.Cells["borrowed_to_date"].Value).Date;
            var today = DateTime.Today;
            using var connection = DbHelper.GetConnection();
            try
            {
                connection.Open(); using var transaction = connection.BeginTransaction();
                decimal fine;
                if (lost)
                {
                    using var costCommand = new MySqlCommand("SELECT bk_cost FROM tblbooks WHERE book_id=@book FOR UPDATE", connection, transaction);
                    costCommand.Parameters.AddWithValue("@book", bookId);
                    fine = Convert.ToDecimal(costCommand.ExecuteScalar() ?? throw new InvalidOperationException("The selected book no longer exists.")) + 100m;
                }
                else
                {
                    var overdueDays = Math.Max(0, (today - dueDate).Days);
                    fine = overdueDays * 5m;
                }

                using (var updateLoan = new MySqlCommand("UPDATE borrower_details SET issue_status=@status WHERE borrower_id=@borrower_id AND issue_status='Issued'", connection, transaction))
                {
                    updateLoan.Parameters.AddWithValue("@status", lost ? "Lost" : "Returned"); updateLoan.Parameters.AddWithValue("@borrower_id", borrowerId);
                    if (updateLoan.ExecuteNonQuery() == 0) { transaction.Rollback(); MessageBox.Show("This loan has already been processed. Refresh the list.", "Returns", MessageBoxButtons.OK, MessageBoxIcon.Warning); LoadIssued(); return; }
                }
                using (var addReturn = new MySqlCommand("INSERT INTO tblreturn (borrower_id, student_id, book_id, return_date, penalty_amount, fine_status) VALUES (@borrower_id, @student, @book, @date, @penalty, @fineStatus)", connection, transaction))
                {
                    addReturn.Parameters.AddWithValue("@borrower_id", borrowerId); addReturn.Parameters.AddWithValue("@student", studentId); addReturn.Parameters.AddWithValue("@book", bookId); addReturn.Parameters.AddWithValue("@date", today); addReturn.Parameters.AddWithValue("@penalty", fine); addReturn.Parameters.AddWithValue("@fineStatus", fine == 0 ? "No Fine" : "Unpaid"); addReturn.ExecuteNonQuery();
                }
                if (!lost)
                {
                    using var stock = new MySqlCommand("UPDATE tblbooks SET no_of_copies_current=LEAST(no_of_copies_actual, no_of_copies_current+@copies) WHERE book_id=@book", connection, transaction);
                    stock.Parameters.AddWithValue("@copies", copies); stock.Parameters.AddWithValue("@book", bookId); stock.ExecuteNonQuery();
                }
                transaction.Commit();
                MessageBox.Show(lost ? $"Book marked lost. Fine: ₱{fine:N2}." : $"Book returned. Fine: ₱{fine:N2}.", "Returns", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadIssued(); LoadReturns();
            }
            catch (MySqlException ex) { MessageBox.Show($"The return operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnWaiveFine_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(DbHelper.CurrentUserRole, "Supervisor", StringComparison.OrdinalIgnoreCase)) { MessageBox.Show("Only a Supervisor may waive a fine.", "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (dgvReturns.CurrentRow is null) { MessageBox.Show("Select a return record first.", "Waive fine", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var row = dgvReturns.CurrentRow;
            if (!string.Equals(Convert.ToString(row.Cells["fine_status"].Value), "Unpaid", StringComparison.OrdinalIgnoreCase) || Convert.ToDecimal(row.Cells["penalty_amount"].Value) <= 0)
            { MessageBox.Show("Only an unpaid fine can be waived.", "Waive fine", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var returnId = Convert.ToInt32(row.Cells["return_id"].Value);
            try
            {
                using var connection = DbHelper.GetConnection(); connection.Open();
                using var command = new MySqlCommand("UPDATE tblreturn SET fine_status='Waived', waived_by=@userId WHERE return_id=@id AND fine_status='Unpaid'", connection);
                command.Parameters.AddWithValue("@userId", DbHelper.CurrentUserId);
                command.Parameters.AddWithValue("@id", returnId);
                if (command.ExecuteNonQuery() == 0) { MessageBox.Show("The fine changed before it could be waived. Refresh and retry.", "Waive fine", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                MessageBox.Show("Fine waived.", "Waive fine", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadReturns();
            }
            catch (MySqlException ex) { MessageBox.Show($"Could not waive the fine. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
