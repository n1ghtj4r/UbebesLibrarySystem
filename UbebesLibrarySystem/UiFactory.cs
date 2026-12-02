using System.Drawing;
using System.Windows.Forms;

namespace UbebesLibrarySystem;

internal static class UiFactory
{
    internal static readonly Color Navy = Color.FromArgb(0x1E, 0x3A, 0x8A);
    internal static readonly Color Surface = Color.FromArgb(0xF8, 0xFA, 0xFC);
    internal static readonly Color Blue = Color.FromArgb(0x25, 0x63, 0xEB);
    internal static readonly Color Emerald = Color.FromArgb(0x05, 0x96, 0x69);
    internal static readonly Color Crimson = Color.FromArgb(0xDC, 0x26, 0x26);
    private static readonly Color Slate = Color.FromArgb(0x33, 0x41, 0x55);

    internal static void SetupForm(Form form, string title, int width = 1000, int height = 700)
    {
        form.AutoScaleMode = AutoScaleMode.Font;
        form.ClientSize = new Size(width, height);
        form.MinimumSize = new Size(width, height);
        form.StartPosition = FormStartPosition.CenterScreen;
        form.BackColor = Surface;
        form.ForeColor = Slate;
        form.Text = title;
        form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
    }

    internal static void ApplyModernStyle(Form form, string title)
    {
        const int headerHeight = 76;
        const int contentInset = 16;
        const int contentTop = headerHeight + 10;
        var originalWidth = form.ClientSize.Width;
        var originalHeight = form.ClientSize.Height;
        var workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        var originalControls = form.Controls.Cast<Control>().ToArray();

        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.BackColor = Surface;
        form.ForeColor = Slate;
        form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        if (form.FormBorderStyle != FormBorderStyle.FixedDialog)
        {
            form.MaximizeBox = true;
            form.MinimumSize = new Size(Math.Min(760, Math.Max(320, workArea.Width - 40)), Math.Min(560, Math.Max(320, workArea.Height - 40)));
            form.MaximumSize = workArea.Size;
        }

        form.ClientSize = new Size(
            Math.Min(originalWidth, Math.Max(320, workArea.Width - 40)),
            Math.Min(originalHeight + headerHeight, Math.Max(320, workArea.Height - 80)));

        var contentSurface = new Panel
        {
            Name = "pnlContentSurface",
            BackColor = Color.White,
            Location = new Point(contentInset, contentTop),
            Size = new Size(Math.Max(1, form.ClientSize.Width - contentInset * 2), Math.Max(1, form.ClientSize.Height - contentTop - 16)),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AutoScroll = true,
            AutoScrollMinSize = new Size(Math.Max(1, originalWidth - contentInset * 2), Math.Max(1, originalHeight - 26))
        };

        foreach (var control in originalControls)
        {
            control.Location = new Point(control.Left, control.Top + headerHeight);
            StyleControl(control);
            contentSurface.Controls.Add(control);
            control.Location = new Point(control.Left - contentInset, control.Top - contentTop);
        }

        var header = new Panel
        {
            Name = "pnlHeader",
            BackColor = Navy,
            Location = Point.Empty,
            Size = new Size(form.ClientSize.Width, headerHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var headerTitle = new Label
        {
            Name = "lblFormHeader",
            Text = title,
            AutoSize = true,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Location = new Point(24, 21)
        };
        header.Controls.Add(headerTitle);
        form.Controls.Add(contentSurface);
        form.Controls.Add(header);
    }

    private static void StyleControl(Control control)
    {
        control.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        if (control is Label label)
        {
            label.ForeColor = Slate;
            if (label.Name == "lblWelcome")
                label.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        }
        else if (control is TextBox textBox)
        {
            textBox.BackColor = Color.White;
            textBox.ForeColor = Slate;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }
        else if (control is ComboBox comboBox)
        {
            comboBox.BackColor = Color.White;
            comboBox.ForeColor = Slate;
            comboBox.FlatStyle = FlatStyle.Flat;
        }
        else if (control is DateTimePicker datePicker)
        {
            datePicker.CalendarMonthBackground = Color.White;
            datePicker.CalendarForeColor = Slate;
        }
        else if (control is Button button)
        {
            var name = button.Name.ToLowerInvariant();
            var text = button.Text.ToLowerInvariant();
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.ForeColor = Color.White;
            if (name.Contains("delete") || name.Contains("waive") || name.Contains("lost") || text.Contains("delete") || text.Contains("waive") || text.Contains("lost"))
                button.BackColor = Crimson;
            else if (name.Contains("pay") || name.Contains("save") || name.Contains("issue") || name.Contains("return"))
                button.BackColor = Emerald;
            else if (name.Contains("search") || name.Contains("refresh") || name.Contains("clear") || text.Contains("refresh") || text.Contains("clear"))
            {
                button.BackColor = Color.FromArgb(0xE2, 0xE8, 0xF0);
                button.ForeColor = Slate;
            }
            else
                button.BackColor = Blue;
        }
        else if (control is DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(0xE2, 0xE8, 0xF0);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Slate;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xBF, 0xDB, 0xFE);
            grid.DefaultCellStyle.SelectionForeColor = Slate;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Surface;
            grid.RowTemplate.Height = 30;
        }
    }

    internal static Label Label(string name, string text, int x, int y, int width = 140)
    {
        var isSectionHeading = name is "lblIssued" or "lblReturns" or "lblFines" or "lblPayments" or "lblAcquisitions" or "lblReportTitle";
        return new Label
        {
            Name = name,
            Text = text,
            AutoSize = false,
            Location = new Point(isSectionHeading ? x : 25, y),
            Size = new Size(isSectionHeading ? width : 140, 24),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10F, isSectionHeading ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = Slate
        };
    }

    internal static TextBox TextBox(string name, int x, int y, int width = 220, bool readOnly = false)
    {
        return new TextBox { Name = name, Location = new Point(175, y), Size = new Size(220, 27), ReadOnly = readOnly, Anchor = AnchorStyles.Top | AnchorStyles.Left, Font = new Font("Segoe UI", 10F, FontStyle.Regular), BackColor = Color.White, ForeColor = Slate, BorderStyle = BorderStyle.FixedSingle };
    }

    internal static Button Button(string name, string text, int x, int y, int width = 110)
    {
        return new Button { Name = name, Text = text, Location = new Point(x, y), Size = new Size(width, 36), UseVisualStyleBackColor = false, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11F, FontStyle.Bold), BackColor = Blue, ForeColor = Color.White, FlatAppearance = { BorderSize = 0 } };
    }

    internal static DataGridView Grid(string name, int x, int y, int width, int height)
    {
        return new DataGridView
        {
            Name = name,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(0xE2, 0xE8, 0xF0),
            EnableHeadersVisualStyles = false,
            ColumnHeadersDefaultCellStyle = { BackColor = Navy, ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) },
            DefaultCellStyle = { BackColor = Color.White, ForeColor = Slate, SelectionBackColor = Color.FromArgb(0xBF, 0xDB, 0xFE), SelectionForeColor = Slate },
            AlternatingRowsDefaultCellStyle = { BackColor = Surface },
            ColumnHeadersHeight = 36,
            RowTemplate = { Height = 30 }
        };
    }

    internal static ComboBox ComboBox(string name, int x, int y, int width = 220)
    {
        return new ComboBox { Name = name, Location = new Point(175, y), Size = new Size(220, 29), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F, FontStyle.Regular), BackColor = Color.White, ForeColor = Slate, FlatStyle = FlatStyle.Flat };
    }

         internal static DateTimePicker DatePicker(string name, int x, int y, int width = 220)
         {
             return new DateTimePicker { Name = name, Location = new Point(175, y), Size = new Size(220, 29), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10F, FontStyle.Regular), CalendarMonthBackground = Color.White, CalendarForeColor = Slate };
         }

         internal static Panel DashboardCard(string title, string value, Color accentColor, int x, int y, int width = 220, int height = 100)
         {
             var card = new Panel
             {
                 BackColor = Color.White,
                 Location = new Point(x, y),
                 Size = new Size(width, height),
                 BorderStyle = BorderStyle.FixedSingle,
                 Anchor = AnchorStyles.Top | AnchorStyles.Left
             };
             card.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(accentColor, 4), 0, 0, card.Width - 1, card.Height - 1);

             var lblTitle = new Label { Text = title, AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Regular), ForeColor = Slate, Location = new Point(12, 12) };
             var lblValue = new Label { Text = value, AutoSize = true, Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = accentColor, Location = new Point(12, 36) };

             card.Controls.Add(lblTitle);
             card.Controls.Add(lblValue);
             return card;
         }

         internal static Panel DashboardButton(string text, Color bgColor, int x, int y, int width = 160, int height = 60, EventHandler? onClick = null)
         {
             var btn = new Panel
             {
                 BackColor = bgColor,
                 Location = new Point(x, y),
                 Size = new Size(width, height),
                 Cursor = Cursors.Hand,
                 Anchor = AnchorStyles.Top | AnchorStyles.Left
             };

             var lblText = new Label
             {
                 Text = text,
                 AutoSize = false,
                 Size = new Size(width, height),
                 TextAlign = ContentAlignment.MiddleCenter,
                 Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                 ForeColor = Color.White,
                 Dock = DockStyle.Fill
             };
             btn.Controls.Add(lblText);

             if (onClick != null)
                 btn.Click += onClick;

             return btn;
         }
    }
