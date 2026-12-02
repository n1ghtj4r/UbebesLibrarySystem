#nullable enable

namespace UbebesLibrarySystem
{
    partial class frmReturn
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblIssued = UiFactory.Label("lblIssued", "Issued loans — select a row, then process", 24, 18, 430);
            dgvIssued = UiFactory.Grid("dgvIssued", 24, 48, 930, 235);
            btnReturn = UiFactory.Button("btnReturn", "Return book", 24, 296, 130); btnLost = UiFactory.Button("btnLost", "Mark lost", 170, 296, 130); btnRefresh = UiFactory.Button("btnRefresh", "Refresh", 316, 296);
            lblReturns = UiFactory.Label("lblReturns", "Processed returns and fines", 24, 350, 350); dgvReturns = UiFactory.Grid("dgvReturns", 24, 380, 930, 220);
            btnWaiveFine = UiFactory.Button("btnWaiveFine", "Waive fine (Supervisor)", 24, 615, 190);
            SuspendLayout(); btnReturn.Click += btnReturn_Click; btnLost.Click += btnLost_Click; btnRefresh.Click += btnRefresh_Click; btnWaiveFine.Click += btnWaiveFine_Click;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 680); MinimumSize = new Size(980, 680);
            Controls.AddRange(new Control[] { lblIssued, dgvIssued, btnReturn, btnLost, btnRefresh, lblReturns, dgvReturns, btnWaiveFine });
            Name = "frmReturn"; Text = "Returns and fines"; UiFactory.ApplyModernStyle(this, "Returns and fines"); ResumeLayout(false); PerformLayout();
        }
        private Label lblIssued = null!, lblReturns = null!; private DataGridView dgvIssued = null!, dgvReturns = null!;
        private Button btnReturn = null!, btnLost = null!, btnRefresh = null!, btnWaiveFine = null!;
    }
}
