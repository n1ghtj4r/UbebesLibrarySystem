using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class frmPayments : Form
    {
        private int? selectedReturnId;
        public frmPayments() { InitializeComponent(); LoadUnpaidFines(); LoadPayments(); RefreshReceiptPreview(); }

        private void LoadUnpaidFines() => DbHelper.LoadGrid("SELECT return_id, student_id, book_id, penalty_amount, fine_status FROM tblreturn WHERE fine_status='Unpaid' AND penalty_amount>0 ORDER BY return_date", dgvFines);
        private void LoadPayments() => DbHelper.LoadGrid("SELECT payment_id, receipt_no, return_id, amount_paid, payment_date FROM tblpayments ORDER BY payment_id DESC", dgvPayments);
        private void btnRefresh_Click(object? sender, EventArgs e) { LoadUnpaidFines(); LoadPayments(); RefreshReceiptPreview(); }

        private void RefreshReceiptPreview()
        {
            try
            {
                using var connection = DbHelper.GetConnection(); connection.Open();
                var prefix = $"OR-{DateTime.Today.Year}-";
                using var command = new MySqlCommand("SELECT COALESCE(MAX(CAST(SUBSTRING_INDEX(receipt_no, '-', -1) AS UNSIGNED)), 0) FROM tblpayments WHERE receipt_no LIKE @prefix", connection);
                command.Parameters.AddWithValue("@prefix", prefix + "%");
                var next = checked(Convert.ToInt32(command.ExecuteScalar() ?? 0) + 1);
                txtReceiptNo.Text = $"{prefix}{next:D4}";
            }
            catch (MySqlException ex)
            {
                txtReceiptNo.Clear();
                MessageBox.Show($"Could not generate the next official receipt number. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFines_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; var row = dgvFines.Rows[e.RowIndex]; selectedReturnId = Convert.ToInt32(row.Cells["return_id"].Value); txtAmount.Text = Convert.ToDecimal(row.Cells["penalty_amount"].Value).ToString("0.00");
        }

        private void btnPay_Click(object? sender, EventArgs e)
        {
            if (selectedReturnId is null || !decimal.TryParse(txtAmount.Text, out var amount) || amount <= 0)
            { MessageBox.Show("Select an unpaid fine and enter a valid payment amount.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var lockName = $"ubebes_library_or_{DateTime.Today.Year}";
            using var connection = DbHelper.GetConnection();
            var lockAcquired = false;
            try
            {
                connection.Open();
                using (var getLock = new MySqlCommand("SELECT GET_LOCK(@lockName, 10)", connection))
                { getLock.Parameters.AddWithValue("@lockName", lockName); lockAcquired = Convert.ToInt32(getLock.ExecuteScalar() ?? 0) == 1; }
                if (!lockAcquired) { MessageBox.Show("Another payment is being recorded. Please retry.", "Payment busy", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                using var transaction = connection.BeginTransaction();
                decimal due;
                using (var readFine = new MySqlCommand("SELECT penalty_amount FROM tblreturn WHERE return_id=@id AND fine_status='Unpaid' FOR UPDATE", connection, transaction))
                { readFine.Parameters.AddWithValue("@id", selectedReturnId.Value); var result = readFine.ExecuteScalar(); if (result is null) { transaction.Rollback(); MessageBox.Show("This fine is no longer unpaid. Refresh and retry.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning); LoadUnpaidFines(); return; } due = Convert.ToDecimal(result); }
                if (amount != due) { transaction.Rollback(); MessageBox.Show($"The full outstanding fine must be paid: ₱{due:N2}.", "Payment amount", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                var year = DateTime.Today.Year;
                var prefix = $"OR-{year}-";
                string receipt;
                using (var lastReceipt = new MySqlCommand("SELECT COALESCE(MAX(CAST(SUBSTRING_INDEX(receipt_no, '-', -1) AS UNSIGNED)), 0) FROM tblpayments WHERE receipt_no LIKE @prefix", connection, transaction))
                {
                    lastReceipt.Parameters.AddWithValue("@prefix", prefix + "%");
                    var lastNumber = Convert.ToInt32(lastReceipt.ExecuteScalar() ?? 0);
                    receipt = $"{prefix}{checked(lastNumber + 1):D4}";
                }
                txtReceiptNo.Text = receipt;
                using (var insert = new MySqlCommand("INSERT INTO tblpayments (receipt_no, return_id, amount_paid, payment_date) VALUES (@receipt, @return, @amount, @date)", connection, transaction))
                {
                    insert.Parameters.AddWithValue("@receipt", receipt); insert.Parameters.AddWithValue("@return", selectedReturnId.Value); insert.Parameters.AddWithValue("@amount", amount); insert.Parameters.AddWithValue("@date", DateTime.Today); insert.ExecuteNonQuery();
                }
                using (var update = new MySqlCommand("UPDATE tblreturn SET fine_status='Paid' WHERE return_id=@id AND fine_status='Unpaid'", connection, transaction))
                { update.Parameters.AddWithValue("@id", selectedReturnId.Value); if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("The fine status changed before payment could be recorded."); }
                transaction.Commit(); MessageBox.Show($"Payment recorded. Official receipt: {receipt}", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information); selectedReturnId = null; txtAmount.Clear(); LoadUnpaidFines(); LoadPayments();
            }
            catch (MySqlException ex) { MessageBox.Show($"The payment operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally
            {
                if (lockAcquired)
                {
                    try
                    {
                        using var release = new MySqlCommand("SELECT RELEASE_LOCK(@lockName)", connection);
                        release.Parameters.AddWithValue("@lockName", lockName);
                        release.ExecuteScalar();
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show($"Could not release the receipt-number lock cleanly. {ex.Message}", "Payment warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }
    }
}
