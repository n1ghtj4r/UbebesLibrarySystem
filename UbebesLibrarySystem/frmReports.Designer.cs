#nullable enable

namespace UbebesLibrarySystem
{
    partial class frmReports
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblAcquisitions = UiFactory.Label("lblAcquisitions", "Record book acquisition", 24, 18, 300);
            lblBookTitle = UiFactory.Label("lblBookTitle", "Book title", 25, 54); txtBookTitle = UiFactory.TextBox("txtBookTitle", 175, 54);
            lblQuantity = UiFactory.Label("lblQuantity", "Quantity", 25, 90); txtQuantity = UiFactory.TextBox("txtQuantity", 175, 90);
            lblTotalCost = UiFactory.Label("lblTotalCost", "Total cost (₱)", 25, 126); txtTotalCost = UiFactory.TextBox("txtTotalCost", 175, 126);
            lblBudget = UiFactory.Label("lblBudget", "Budget (₱)", 25, 162); txtBudget = UiFactory.TextBox("txtBudget", 175, 162);
            lblSalvage = UiFactory.Label("lblSalvage", "Salvage value (₱)", 25, 198); txtSalvage = UiFactory.TextBox("txtSalvage", 175, 198);
            lblUsefulLife = UiFactory.Label("lblUsefulLife", "Useful life (years)", 25, 234); txtUsefulLife = UiFactory.TextBox("txtUsefulLife", 175, 234);
            lblAcqDate = UiFactory.Label("lblAcqDate", "Acquisition date", 25, 270); dtpAcqDate = UiFactory.DatePicker("dtpAcqDate", 175, 270);
            btnSaveAcquisition = UiFactory.Button("btnSaveAcquisition", "Save acquisition", 420, 310, 170);
            btnFinesReport = UiFactory.Button("btnFinesReport", "Fines collected per day", 24, 356, 210); btnBudgetReport = UiFactory.Button("btnBudgetReport", "Budget vs. actual", 250, 356, 180);
            lblReportTitle = UiFactory.Label("lblReportTitle", "Choose a report", 24, 400, 900); dgvReports = UiFactory.Grid("dgvReports", 24, 430, 930, 340);
            SuspendLayout(); btnSaveAcquisition.Click += btnSaveAcquisition_Click; btnFinesReport.Click += btnFinesReport_Click; btnBudgetReport.Click += btnBudgetReport_Click;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 780); MinimumSize = new Size(980, 780);
            Controls.AddRange(new Control[] { lblAcquisitions, lblBookTitle, txtBookTitle, lblQuantity, txtQuantity, lblTotalCost, txtTotalCost, lblBudget, txtBudget, lblSalvage, txtSalvage, lblUsefulLife, txtUsefulLife, lblAcqDate, dtpAcqDate, btnSaveAcquisition, btnFinesReport, btnBudgetReport, lblReportTitle, dgvReports });
            Name = "frmReports"; Text = "Acquisitions and reports"; UiFactory.ApplyModernStyle(this, "Acquisitions and reports"); ResumeLayout(false); PerformLayout();
        }
        private Label lblAcquisitions = null!, lblBookTitle = null!, lblQuantity = null!, lblTotalCost = null!, lblBudget = null!, lblSalvage = null!, lblUsefulLife = null!, lblAcqDate = null!, lblReportTitle = null!;
        private TextBox txtBookTitle = null!, txtQuantity = null!, txtTotalCost = null!, txtBudget = null!, txtSalvage = null!, txtUsefulLife = null!;
        private DateTimePicker dtpAcqDate = null!; private Button btnSaveAcquisition = null!, btnFinesReport = null!, btnBudgetReport = null!; private DataGridView dgvReports = null!;
    }
}
