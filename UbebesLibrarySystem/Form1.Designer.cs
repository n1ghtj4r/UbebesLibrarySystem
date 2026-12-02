#nullable enable

namespace UbebesLibrarySystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblTitle = new Label(); lblUsername = new Label(); lblPassword = new Label(); txtUsername = new TextBox(); txtPassword = new TextBox(); btnLogin = new Button(); SuspendLayout();
            lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lblTitle.Location = new Point(45, 28); lblTitle.Name = "lblTitle"; lblTitle.Text = "Staff sign in";
            lblUsername.AutoSize = false; lblUsername.Location = new Point(25, 105); lblUsername.Size = new Size(140, 24); lblUsername.Text = "Username";
            lblPassword.AutoSize = false; lblPassword.Location = new Point(25, 159); lblPassword.Size = new Size(140, 24); lblPassword.Text = "Password";
            txtUsername.Location = new Point(175, 103); txtUsername.Name = "txtUsername"; txtUsername.Size = new Size(220, 27); txtUsername.TabIndex = 0;
            txtPassword.Location = new Point(175, 157); txtPassword.Name = "txtPassword"; txtPassword.PasswordChar = '*'; txtPassword.Size = new Size(220, 27); txtPassword.TabIndex = 1;
            btnLogin.Location = new Point(175, 207); btnLogin.Name = "btnLogin"; btnLogin.Size = new Size(220, 38); btnLogin.TabIndex = 2; btnLogin.Text = "Sign in"; btnLogin.UseVisualStyleBackColor = true; btnLogin.Click += btnLogin_Click;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(430, 290); Controls.AddRange(new Control[] { lblTitle, lblUsername, txtUsername, lblPassword, txtPassword, btnLogin });
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; Name = "Form1"; Text = "Ubebes Library - Sign in"; UiFactory.ApplyModernStyle(this, "Ubebes Library"); lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold); ResumeLayout(false); PerformLayout();
        }
        private Label lblTitle = null!, lblUsername = null!, lblPassword = null!; private TextBox txtUsername = null!, txtPassword = null!; private Button btnLogin = null!;
    }
}
