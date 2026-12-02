#nullable enable

namespace UbebesLibrarySystem
{
    partial class frmPayments
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblFines = UiFactory.Label("lblFines", "Outstanding fines — select one to pay", 24, 18, 430); dgvFines = UiFactory.Grid("dgvFines", 24, 48, 930, 235);
            lblAmount = UiFactory.Label("lblAmount", "Payment amount (₱)", 25, 296, 140); txtAmount = UiFactory.TextBox("txtAmount", 175, 296, 220);
            lblReceiptNo = UiFactory.Label("lblReceiptNo", "Official receipt", 25, 336, 140); txtReceiptNo = UiFactory.TextBox("txtReceiptNo", 175, 336, 220, true);
            btnPay = UiFactory.Button("btnPay", "Record payment", 420, 296, 150); btnRefresh = UiFactory.Button("btnRefresh", "Refresh", 585, 296);
            lblPayments = UiFactory.Label("lblPayments", "Payment history", 24, 380, 300); dgvPayments = UiFactory.Grid("dgvPayments", 24, 410, 930, 230);
            SuspendLayout(); dgvFines.CellClick += dgvFines_CellClick; btnPay.Click += btnPay_Click; btnRefresh.Click += btnRefresh_Click;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 680); MinimumSize = new Size(980, 680);
            Controls.AddRange(new Control[] { lblFines, dgvFines, lblAmount, txtAmount, lblReceiptNo, txtReceiptNo, btnPay, btnRefresh, lblPayments, dgvPayments });
            Name = "frmPayments"; Text = "Payments"; UiFactory.ApplyModernStyle(this, "Payments"); ResumeLayout(false); PerformLayout();
        }
        private Label lblFines = null!, lblAmount = null!, lblReceiptNo = null!, lblPayments = null!; private TextBox txtAmount = null!, txtReceiptNo = null!;
        private Button btnPay = null!, btnRefresh = null!; private DataGridView dgvFines = null!, dgvPayments = null!;
    }
}
