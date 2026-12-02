#nullable enable

namespace UbebesLibrarySystem
{
    partial class frmBorrow
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblStudent = UiFactory.Label("lblStudent", "Member", 24, 24); cmbStudent = UiFactory.ComboBox("cmbStudent", 160, 24, 260);
            lblBook = UiFactory.Label("lblBook", "Available book", 24, 64); cmbBook = UiFactory.ComboBox("cmbBook", 160, 64, 420);
            lblCopies = UiFactory.Label("lblCopies", "Copies", 24, 104); txtCopies = UiFactory.TextBox("txtCopies", 160, 104, 100);
            lblFrom = UiFactory.Label("lblFrom", "Issue date", 24, 144); dtpFrom = UiFactory.DatePicker("dtpFrom", 160, 144);
            lblTo = UiFactory.Label("lblTo", "Due date", 24, 184); dtpTo = UiFactory.DatePicker("dtpTo", 160, 184);
            btnIssue = UiFactory.Button("btnIssue", "Issue books", 440, 104, 130); btnRefresh = UiFactory.Button("btnRefresh", "Refresh", 590, 104);
            dgvIssued = UiFactory.Grid("dgvIssued", 24, 240, 930, 410); SuspendLayout(); btnIssue.Click += btnIssue_Click; btnRefresh.Click += btnRefresh_Click;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 680); MinimumSize = new Size(980, 680);
            Controls.AddRange(new Control[] { lblStudent, cmbStudent, lblBook, cmbBook, lblCopies, txtCopies, lblFrom, dtpFrom, lblTo, dtpTo, btnIssue, btnRefresh, dgvIssued });
            Name = "frmBorrow"; Text = "Issue books"; UiFactory.ApplyModernStyle(this, "Issue books"); ResumeLayout(false); PerformLayout();
        }
        private Label lblStudent = null!, lblBook = null!, lblCopies = null!, lblFrom = null!, lblTo = null!; private ComboBox cmbStudent = null!, cmbBook = null!;
        private TextBox txtCopies = null!; private DateTimePicker dtpFrom = null!, dtpTo = null!; private Button btnIssue = null!, btnRefresh = null!; private DataGridView dgvIssued = null!;
    }
}
