#nullable enable

namespace UbebesLibrarySystem
{
    partial class frmUsers
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblUsername = UiFactory.Label("lblUsername", "Username", 24, 22); txtUsername = UiFactory.TextBox("txtUsername", 160, 22);
            lblPassword = UiFactory.Label("lblPassword", "Password", 24, 58); txtPassword = UiFactory.TextBox("txtPassword", 160, 58); txtPassword.UseSystemPasswordChar = true;
            lblFullName = UiFactory.Label("lblFullName", "Full name", 24, 94); txtFullName = UiFactory.TextBox("txtFullName", 160, 94);
            lblRole = UiFactory.Label("lblRole", "Role", 24, 130); cmbRole = UiFactory.ComboBox("cmbRole", 160, 130);
            btnAdd = UiFactory.Button("btnAdd", "Add", 420, 22); btnUpdate = UiFactory.Button("btnUpdate", "Update", 540, 22); btnDelete = UiFactory.Button("btnDelete", "Delete", 660, 22); btnClear = UiFactory.Button("btnClear", "Clear", 780, 22);
            lblSearch = UiFactory.Label("lblSearch", "Search", 25, 180); txtSearch = UiFactory.TextBox("txtSearch", 175, 180); btnSearch = UiFactory.Button("btnSearch", "Search", 520, 176);
            dgvUsers = UiFactory.Grid("dgvUsers", 24, 225, 930, 425); SuspendLayout();
            btnAdd.Click += btnAdd_Click; btnUpdate.Click += btnUpdate_Click; btnDelete.Click += btnDelete_Click; btnClear.Click += btnClear_Click; btnSearch.Click += btnSearch_Click; dgvUsers.CellClick += dgvUsers_CellClick;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 680); MinimumSize = new Size(980, 680);
            Controls.AddRange(new Control[] { lblUsername, txtUsername, lblPassword, txtPassword, lblFullName, txtFullName, lblRole, cmbRole, btnAdd, btnUpdate, btnDelete, btnClear, lblSearch, txtSearch, btnSearch, dgvUsers });
            Name = "frmUsers"; Text = "User management"; UiFactory.ApplyModernStyle(this, "User management"); ResumeLayout(false); PerformLayout();
        }
        private Label lblUsername = null!, lblPassword = null!, lblFullName = null!, lblRole = null!, lblSearch = null!;
        private TextBox txtUsername = null!, txtPassword = null!, txtFullName = null!, txtSearch = null!;
        private ComboBox cmbRole = null!; private Button btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnClear = null!, btnSearch = null!; private DataGridView dgvUsers = null!;
    }
}
