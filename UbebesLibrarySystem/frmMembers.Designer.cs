namespace UbebesLibrarySystem
{
    partial class frmMembers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = UiFactory.Label("lblName", "Member name", 24, 22); lblSex = UiFactory.Label("lblSex", "Sex", 24, 58); lblDob = UiFactory.Label("lblDob", "Date of birth", 24, 94); lblDepartment = UiFactory.Label("lblDepartment", "Department", 24, 130); lblContact = UiFactory.Label("lblContact", "Contact number", 24, 166);
            txtName = UiFactory.TextBox("txtName", 160, 22); txtSex = UiFactory.TextBox("txtSex", 160, 58); dtpDateOfBirth = UiFactory.DatePicker("dtpDateOfBirth", 160, 94); txtDepartment = UiFactory.TextBox("txtDepartment", 160, 130); txtContact = UiFactory.TextBox("txtContact", 160, 166);
            btnAdd = UiFactory.Button("btnAdd", "Add", 420, 22); btnUpdate = UiFactory.Button("btnUpdate", "Update", 540, 22); btnDelete = UiFactory.Button("btnDelete", "Delete", 660, 22); btnClear = UiFactory.Button("btnClear", "Clear", 780, 22);
            lblSearch = UiFactory.Label("lblSearch", "Search", 25, 220); txtSearch = UiFactory.TextBox("txtSearch", 175, 220); btnSearch = UiFactory.Button("btnSearch", "Search", 520, 216); dgvMembers = UiFactory.Grid("dgvMembers", 24, 260, 930, 390); SuspendLayout();
            btnAdd.Click += btnAdd_Click; btnUpdate.Click += btnUpdate_Click; btnDelete.Click += btnDelete_Click; btnClear.Click += btnClear_Click; btnSearch.Click += btnSearch_Click; dgvMembers.CellClick += dgvMembers_CellClick;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 680); MinimumSize = new Size(980, 680); Controls.AddRange(new Control[] { lblName, txtName, lblSex, txtSex, lblDob, dtpDateOfBirth, lblDepartment, txtDepartment, lblContact, txtContact, btnAdd, btnUpdate, btnDelete, btnClear, lblSearch, txtSearch, btnSearch, dgvMembers });
            Name = "frmMembers"; Text = "Members"; UiFactory.ApplyModernStyle(this, "Library members"); ResumeLayout(false); PerformLayout();
        }

        private Label lblName = null!, lblSex = null!, lblDob = null!, lblDepartment = null!, lblContact = null!, lblSearch = null!;
        private TextBox txtName = null!, txtSex = null!, txtDepartment = null!, txtContact = null!, txtSearch = null!; private DateTimePicker dtpDateOfBirth = null!;
        private Button btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnClear = null!, btnSearch = null!; private DataGridView dgvMembers = null!;

        #endregion
    }
}
