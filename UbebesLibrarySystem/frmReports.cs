using System.Data;
using MySqlConnector;

namespace UbebesLibrarySystem
{
    public partial class frmReports : Form
    {
        public frmReports() { InitializeComponent(); dtpAcqDate.Value = DateTime.Today; }

        private void btnSaveAcquisition_Click(object? sender, EventArgs e)
        {
            var title = txtBookTitle.Text.Trim();
            if (title.Length == 0 || !int.TryParse(txtQuantity.Text, out var quantity) || quantity <= 0 ||
                !decimal.TryParse(txtTotalCost.Text, out var totalCost) || totalCost < 0 ||
                !decimal.TryParse(txtBudget.Text, out var budget) || budget < 0 ||
                !decimal.TryParse(txtSalvage.Text, out var salvage) || salvage < 0 || salvage > totalCost ||
                !int.TryParse(txtUsefulLife.Text, out var usefulLife) || usefulLife <= 0)
            {
                MessageBox.Show("Enter a title, positive quantity and useful life, non-negative costs/budget/salvage, and salvage no greater than total cost.", "Check acquisition details", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            try
            {
                using var connection = DbHelper.GetConnection(); connection.Open();
                using var command = new MySqlCommand("INSERT INTO tblacquisitions (book_title, quantity, total_cost, budget_allocated, salvage_value, useful_life_years, acq_date) VALUES (@title, @quantity, @cost, @budget, @salvage, @life, @date)", connection);
                command.Parameters.AddWithValue("@title", title); command.Parameters.AddWithValue("@quantity", quantity); command.Parameters.AddWithValue("@cost", totalCost); command.Parameters.AddWithValue("@budget", budget); command.Parameters.AddWithValue("@salvage", salvage); command.Parameters.AddWithValue("@life", usefulLife); command.Parameters.AddWithValue("@date", dtpAcqDate.Value.Date);
                command.ExecuteNonQuery(); MessageBox.Show("Acquisition recorded.", "Acquisitions", MessageBoxButtons.OK, MessageBoxIcon.Information); txtBookTitle.Clear(); txtQuantity.Clear(); txtTotalCost.Clear(); txtBudget.Clear(); txtSalvage.Clear(); txtUsefulLife.Clear();
            }
            catch (MySqlException ex) { MessageBox.Show($"Could not record the acquisition. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnFinesReport_Click(object? sender, EventArgs e)
        {
            try
            {
                using var connection = DbHelper.GetConnection(); connection.Open();
                using var command = new MySqlCommand("SELECT DATE(payment_date) AS collected_date, SUM(amount_paid) AS total_collected FROM tblpayments GROUP BY DATE(payment_date) ORDER BY DATE(payment_date)", connection);
                var table = new DataTable(); using var adapter = new MySqlDataAdapter(command); adapter.Fill(table);
                var total = table.Rows.Cast<DataRow>().Sum(row => Convert.ToDecimal(row["total_collected"]));
                var reportTable = new DataTable();
                reportTable.Columns.Add("collected_date", typeof(string));
                reportTable.Columns.Add("total_collected", typeof(decimal));
                foreach (DataRow row in table.Rows)
                    reportTable.Rows.Add(Convert.ToDateTime(row["collected_date"]).ToString("yyyy-MM-dd"), Convert.ToDecimal(row["total_collected"]));
                reportTable.Rows.Add("Total", total);
                dgvReports.DataSource = reportTable; lblReportTitle.Text = $"Fines collected per day — total: ₱{total:N2}";
            }
            catch (MySqlException ex) { ShowReportError(ex); }
        }

        private void btnBudgetReport_Click(object? sender, EventArgs e)
        {
            try
            {
                using var connection = DbHelper.GetConnection(); connection.Open();
                const string sql = "SELECT YEAR(acq_date) AS report_year, SUM(budget_allocated) AS budget_allocated, SUM(total_cost) AS actual_cost, SUM(budget_allocated-total_cost) AS variance, CASE WHEN SUM(budget_allocated-total_cost)>=0 THEN 'Favorable' ELSE 'Unfavorable' END AS variance_status, SUM((total_cost-salvage_value)/useful_life_years) AS annual_straight_line_depreciation FROM tblacquisitions WHERE useful_life_years>0 GROUP BY YEAR(acq_date) ORDER BY report_year";
                using var command = new MySqlCommand(sql, connection); var table = new DataTable(); using var adapter = new MySqlDataAdapter(command); adapter.Fill(table);
                dgvReports.DataSource = table; lblReportTitle.Text = "Budget vs. actual variance and annual straight-line depreciation";
            }
            catch (MySqlException ex) { ShowReportError(ex); }
        }

        private static void ShowReportError(MySqlException ex) => MessageBox.Show($"Could not generate the report. {ex.Message}", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
