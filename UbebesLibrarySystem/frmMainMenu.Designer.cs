namespace UbebesLibrarySystem
{
    partial class frmMainMenu
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblWelcome = new Label(); btnBooks = new Button(); btnMembers = new Button(); btnUsers = new Button(); btnBorrow = new Button(); btnReturn = new Button(); btnPayments = new Button(); btnReports = new Button(); SuspendLayout();
            lblWelcome.AutoSize = true; lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblWelcome.Location = new Point(35, 28); lblWelcome.Name = "lblWelcome"; lblWelcome.Text = "Ubebes Library";
            AddMenuButton(btnBooks, "Books", 45, 100, OpenBooks); AddMenuButton(btnMembers, "Members", 265, 100, OpenMembers); AddMenuButton(btnUsers, "Users", 485, 100, OpenUsers);
            AddMenuButton(btnBorrow, "Issue books", 45, 180, OpenBorrow); AddMenuButton(btnReturn, "Returns / lost books", 265, 180, OpenReturn); AddMenuButton(btnPayments, "Payments", 485, 180, OpenPayments); AddMenuButton(btnReports, "Reports and acquisitions", 265, 260, OpenReports);
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(710, 350); Controls.Add(lblWelcome); Controls.AddRange(new Control[] { btnBooks, btnMembers, btnUsers, btnBorrow, btnReturn, btnPayments, btnReports });
            Name = "frmMainMenu"; Text = "Ubebes Library - Main menu"; UiFactory.ApplyModernStyle(this, "Ubebes Library"); ResumeLayout(false); PerformLayout();
        }
        private static void AddMenuButton(Button button, string text, int x, int y, EventHandler handler)
        { button.Location = new Point(x, y); button.Size = new Size(180, 52); button.Text = text; button.UseVisualStyleBackColor = true; button.Click += handler; }
        private Label lblWelcome = null!; private Button btnBooks = null!, btnMembers = null!, btnUsers = null!, btnBorrow = null!, btnReturn = null!, btnPayments = null!, btnReports = null!;
    }
}
