namespace UbebesLibrarySystem
{
    partial class frmBooks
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
            lblTitle = UiFactory.Label("lblTitle", "Title", 24, 22); lblAuthor = UiFactory.Label("lblAuthor", "Author", 24, 58); lblCost = UiFactory.Label("lblCost", "Cost", 24, 94); lblActual = UiFactory.Label("lblActual", "Actual copies", 24, 130); lblCurrent = UiFactory.Label("lblCurrent", "Available copies", 24, 166);
            txtTitle = UiFactory.TextBox("txtTitle", 160, 22); txtAuthor = UiFactory.TextBox("txtAuthor", 160, 58); txtCost = UiFactory.TextBox("txtCost", 160, 94); txtCopiesActual = UiFactory.TextBox("txtCopiesActual", 160, 130); txtCopiesCurrent = UiFactory.TextBox("txtCopiesCurrent", 160, 166);
            btnAdd = UiFactory.Button("btnAdd", "Add", 420, 22); btnUpdate = UiFactory.Button("btnUpdate", "Update", 540, 22); btnDelete = UiFactory.Button("btnDelete", "Delete", 660, 22); btnClear = UiFactory.Button("btnClear", "Clear", 780, 22);
            lblSearch = UiFactory.Label("lblSearch", "Search", 25, 220); txtSearch = UiFactory.TextBox("txtSearch", 175, 220); btnSearch = UiFactory.Button("btnSearch", "Search", 510, 216); dgvBooks = UiFactory.Grid("dgvBooks", 24, 260, 930, 390); SuspendLayout();
            btnAdd.Click += btnAdd_Click; btnUpdate.Click += btnUpdate_Click; btnDelete.Click += btnDelete_Click; btnClear.Click += btnClear_Click; btnSearch.Click += btnSearch_Click; dgvBooks.CellClick += dgvBooks_CellClick;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 680); MinimumSize = new Size(980, 680); Controls.AddRange(new Control[] { lblTitle, txtTitle, lblAuthor, txtAuthor, lblCost, txtCost, lblActual, txtCopiesActual, lblCurrent, txtCopiesCurrent, btnAdd, btnUpdate, btnDelete, btnClear, lblSearch, txtSearch, btnSearch, dgvBooks });
            Name = "frmBooks"; Text = "Books"; UiFactory.ApplyModernStyle(this, "Book collection"); ResumeLayout(false); PerformLayout();
        }

        private Label lblTitle = null!, lblAuthor = null!, lblCost = null!, lblActual = null!, lblCurrent = null!, lblSearch = null!;
        private TextBox txtTitle = null!, txtAuthor = null!, txtCost = null!, txtCopiesActual = null!, txtCopiesCurrent = null!, txtSearch = null!;
        private Button btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnClear = null!, btnSearch = null!; private DataGridView dgvBooks = null!;

        #endregion
    }
}
