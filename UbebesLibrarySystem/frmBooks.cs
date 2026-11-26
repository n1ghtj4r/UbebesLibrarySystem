using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class frmBooks : Form
    {
        private int? selectedBookId;

        public frmBooks()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            DbHelper.LoadGrid("SELECT book_id, bktitle, bkauthor, bk_cost, no_of_copies_actual, no_of_copies_current FROM tblbooks WHERE bktitle LIKE @search OR bkauthor LIKE @search ORDER BY bktitle",
                dgvBooks, new Dictionary<string, object?> { ["@search"] = $"%{txtSearch.Text.Trim()}%" });
        }

        private void btnSearch_Click(object? sender, EventArgs e) => LoadBooks();
        private void btnClear_Click(object? sender, EventArgs e) { ClearInputs(); txtSearch.Clear(); LoadBooks(); }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadBook(out var title, out var author, out var cost, out var actual, out var current)) return;
            if (RunCommand("INSERT INTO tblbooks (bktitle, bkauthor, bk_cost, no_of_copies_actual, no_of_copies_current) VALUES (@title, @author, @cost, @actual, @current)",
                ("@title", title), ("@author", author), ("@cost", cost), ("@actual", actual), ("@current", current)))
                FinishSave("Book added.");
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedBookId is null) { ShowSelectMessage(); return; }
            if (!TryReadBook(out var title, out var author, out var cost, out var actual, out var current)) return;
            if (RunCommand("UPDATE tblbooks SET bktitle=@title, bkauthor=@author, bk_cost=@cost, no_of_copies_actual=@actual, no_of_copies_current=@current WHERE book_id=@id",
                ("@title", title), ("@author", author), ("@cost", cost), ("@actual", actual), ("@current", current), ("@id", selectedBookId.Value)))
                FinishSave("Book updated.");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedBookId is null) { ShowSelectMessage(); return; }
            if (MessageBox.Show("Delete the selected book?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (RunCommand("DELETE FROM tblbooks WHERE book_id=@id", ("@id", selectedBookId.Value))) FinishSave("Book deleted.");
        }

        private bool TryReadBook(out string title, out string author, out decimal cost, out int actual, out int current)
        {
            title = txtTitle.Text.Trim(); author = txtAuthor.Text.Trim(); cost = 0; actual = 0; current = 0;
            if (title.Length == 0 || author.Length == 0 || !decimal.TryParse(txtCost.Text, out cost) || cost < 0 ||
                !int.TryParse(txtCopiesActual.Text, out actual) || actual < 0 || !int.TryParse(txtCopiesCurrent.Text, out current) || current < 0 || current > actual)
            {
                MessageBox.Show("Enter a title, author, non-negative cost, and valid copy counts (current copies cannot exceed actual copies).", "Check book details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            catch (MySqlException ex) { ShowDatabaseError(ex); return false; }
        }

        private void dgvBooks_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvBooks.Rows[e.RowIndex];
            selectedBookId = Convert.ToInt32(row.Cells["book_id"].Value);
            txtTitle.Text = Convert.ToString(row.Cells["bktitle"].Value) ?? string.Empty;
            txtAuthor.Text = Convert.ToString(row.Cells["bkauthor"].Value) ?? string.Empty;
            txtCost.Text = Convert.ToString(row.Cells["bk_cost"].Value) ?? "0";
            txtCopiesActual.Text = Convert.ToString(row.Cells["no_of_copies_actual"].Value) ?? "0";
            txtCopiesCurrent.Text = Convert.ToString(row.Cells["no_of_copies_current"].Value) ?? "0";
        }

        private void FinishSave(string message) { MessageBox.Show(message, "Books", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearInputs(); LoadBooks(); }
        private void ClearInputs() { selectedBookId = null; txtTitle.Clear(); txtAuthor.Clear(); txtCost.Clear(); txtCopiesActual.Clear(); txtCopiesCurrent.Clear(); }
        private static void ShowSelectMessage() => MessageBox.Show("Select a book in the list first.", "Books", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void ShowDatabaseError(MySqlException ex) => MessageBox.Show($"The book operation failed. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
