#nullable enable

namespace UbebesLibrarySystem
{
    partial class frmMainMenu
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            lblBooksHeader = new Label(); lblBooks = new Label();
            lblMembersHeader = new Label(); lblMembers = new Label();
            lblIssuedHeader = new Label(); lblIssued = new Label();
            lblFinesHeader = new Label(); lblFines = new Label();
            btnBooks = new Button(); btnMembers = new Button(); btnUsers = new Button();
            btnBorrow = new Button(); btnReturn = new Button(); btnPayments = new Button(); btnReports = new Button();
            SuspendLayout();

            lblWelcome.AutoSize = false;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(0, 28);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Text = "Library system | Signed in as Supervisor";
            lblWelcome.Size = new Size(820, 38);
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.ForeColor = UiFactory.Navy;

            lblBooksHeader.AutoSize = true; lblBooksHeader.Font = new Font("Segoe UI", 10F); lblBooksHeader.Location = new Point(0, 100); lblBooksHeader.Name = "lblBooksHeader"; lblBooksHeader.Text = "Total Books";
            lblBooks.AutoSize = true; lblBooks.Font = new Font("Segoe UI", 28F, FontStyle.Bold); lblBooks.Location = new Point(0, 124); lblBooks.Name = "lblBooks"; lblBooks.Text = "0"; lblBooks.ForeColor = UiFactory.Blue;

            lblMembersHeader.AutoSize = true; lblMembersHeader.Font = new Font("Segoe UI", 10F); lblMembersHeader.Location = new Point(210, 100); lblMembersHeader.Name = "lblMembersHeader"; lblMembersHeader.Text = "Total Members";
            lblMembers.AutoSize = true; lblMembers.Font = new Font("Segoe UI", 28F, FontStyle.Bold); lblMembers.Location = new Point(210, 124); lblMembers.Name = "lblMembers"; lblMembers.Text = "0"; lblMembers.ForeColor = UiFactory.Emerald;

            lblIssuedHeader.AutoSize = true; lblIssuedHeader.Font = new Font("Segoe UI", 10F); lblIssuedHeader.Location = new Point(420, 100); lblIssuedHeader.Name = "lblIssuedHeader"; lblIssuedHeader.Text = "Issued Loans";
            lblIssued.AutoSize = true; lblIssued.Font = new Font("Segoe UI", 28F, FontStyle.Bold); lblIssued.Location = new Point(420, 124); lblIssued.Name = "lblIssued"; lblIssued.Text = "0"; lblIssued.ForeColor = Color.FromArgb(0xF59E0B);

            lblFinesHeader.AutoSize = true; lblFinesHeader.Font = new Font("Segoe UI", 10F); lblFinesHeader.Location = new Point(630, 100); lblFinesHeader.Name = "lblFinesHeader"; lblFinesHeader.Text = "Unpaid Fines";
            lblFines.AutoSize = true; lblFines.Font = new Font("Segoe UI", 28F, FontStyle.Bold); lblFines.Location = new Point(630, 124); lblFines.Name = "lblFines"; lblFines.Text = "0"; lblFines.ForeColor = UiFactory.Crimson;

            AddMenuButton(btnBooks, "Books", 150, 230, OpenBooks);
            AddMenuButton(btnMembers, "Members", 330, 230, OpenMembers);
            AddMenuButton(btnUsers, "Users", 510, 230, OpenUsers);
            AddMenuButton(btnBorrow, "Issue Books", 150, 300, OpenBorrow);
            AddMenuButton(btnReturn, "Returns", 330, 300, OpenReturn);
            AddMenuButton(btnPayments, "Payments", 510, 300, OpenPayments);
            AddMenuButton(btnReports, "Reports", 330, 370, OpenReports);

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 480);
            MinimumSize = new Size(800, 400);
            Controls.AddRange(new Control[] { lblWelcome, lblBooksHeader, lblBooks, lblMembersHeader, lblMembers, lblIssuedHeader, lblIssued, lblFinesHeader, lblFines, btnBooks, btnMembers, btnUsers, btnBorrow, btnReturn, btnPayments, btnReports });
            Name = "frmMainMenu";
            Text = "Ubebes Library - Main menu";
            BackColor = UiFactory.Surface;
            StartPosition = FormStartPosition.CenterScreen;
            Resize += CenterDashboard;
            Shown += CenterDashboard;
            ResumeLayout(false);
            PerformLayout();
        }

        private static void AddMenuButton(Button button, string text, int x, int y, EventHandler handler)
        {
            button.Location = new Point(x, y);
            button.Size = new Size(160, 52);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.BackColor = UiFactory.Blue;
            button.ForeColor = Color.White;
            button.Click += handler;
        }

        private void CenterDashboard(object? sender, EventArgs e)
        {
            const int contentWidth = 820;
            const int contentHeight = 422;
            float scale = Math.Min(1f, Math.Min(
                Math.Max(1, ClientSize.Width - 32) / (float)contentWidth,
                Math.Max(1, ClientSize.Height - 32) / (float)contentHeight));
            int scaledWidth = (int)(contentWidth * scale);
            int scaledHeight = (int)(contentHeight * scale);
            int left = Math.Max(0, (ClientSize.Width - scaledWidth) / 2);
            int top = Math.Max(0, (ClientSize.Height - scaledHeight) / 2);

            SetDashboardBounds(lblWelcome, left, top + (int)(28 * scale), 820, 38, scale);
            SetDashboardBounds(lblBooksHeader, left, top + (int)(100 * scale), 170, 24, scale);
            SetDashboardBounds(lblBooks, left, top + (int)(124 * scale), 170, 52, scale);
            SetDashboardBounds(lblMembersHeader, left + (int)(210 * scale), top + (int)(100 * scale), 170, 24, scale);
            SetDashboardBounds(lblMembers, left + (int)(210 * scale), top + (int)(124 * scale), 170, 52, scale);
            SetDashboardBounds(lblIssuedHeader, left + (int)(420 * scale), top + (int)(100 * scale), 170, 24, scale);
            SetDashboardBounds(lblIssued, left + (int)(420 * scale), top + (int)(124 * scale), 170, 52, scale);
            SetDashboardBounds(lblFinesHeader, left + (int)(630 * scale), top + (int)(100 * scale), 170, 24, scale);
            SetDashboardBounds(lblFines, left + (int)(630 * scale), top + (int)(124 * scale), 170, 52, scale);
            SetDashboardBounds(btnBooks, left + (int)(150 * scale), top + (int)(230 * scale), 160, 52, scale);
            SetDashboardBounds(btnMembers, left + (int)(330 * scale), top + (int)(230 * scale), 160, 52, scale);
            SetDashboardBounds(btnUsers, left + (int)(510 * scale), top + (int)(230 * scale), 160, 52, scale);
            SetDashboardBounds(btnBorrow, left + (int)(150 * scale), top + (int)(300 * scale), 160, 52, scale);
            SetDashboardBounds(btnReturn, left + (int)(330 * scale), top + (int)(300 * scale), 160, 52, scale);
            SetDashboardBounds(btnPayments, left + (int)(510 * scale), top + (int)(300 * scale), 160, 52, scale);
            SetDashboardBounds(btnReports, left + (int)(330 * scale), top + (int)(370 * scale), 160, 52, scale);
        }

        private static void SetDashboardBounds(Control control, int x, int y, int width, int height, float scale)
        {
            control.SetBounds(x, y, Math.Max(1, (int)(width * scale)), Math.Max(1, (int)(height * scale)));
        }

        private Label lblWelcome = null!;
        private Label lblBooksHeader = null!, lblBooks = null!, lblMembersHeader = null!, lblMembers = null!, lblIssuedHeader = null!, lblIssued = null!, lblFinesHeader = null!, lblFines = null!;
        private Button btnBooks = null!, btnMembers = null!, btnUsers = null!, btnBorrow = null!, btnReturn = null!, btnPayments = null!, btnReports = null!;
    }
}
