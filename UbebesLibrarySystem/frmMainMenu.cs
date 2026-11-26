namespace UbebesLibrarySystem
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
            lblWelcome.Text = $"Library system  |  Signed in as {DbHelper.CurrentUserRole}";
        }

        private void OpenBooks(object? sender, EventArgs e) => OpenChild(new frmBooks());
        private void OpenMembers(object? sender, EventArgs e) => OpenChild(new frmMembers());
        private void OpenUsers(object? sender, EventArgs e) => OpenChild(new frmUsers());
        private void OpenBorrow(object? sender, EventArgs e) => OpenChild(new frmBorrow());
        private void OpenReturn(object? sender, EventArgs e) => OpenChild(new frmReturn());
        private void OpenPayments(object? sender, EventArgs e) => OpenChild(new frmPayments());
        private void OpenReports(object? sender, EventArgs e) => OpenChild(new frmReports());

        private void OpenChild(Form form)
        {
            using (form)
                form.ShowDialog(this);
        }
    }
}
