using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

internal sealed class DoctorForm : Form
{
    static readonly Color Canvas = Color.FromArgb(15, 17, 21);
    static readonly Color Surface = Color.FromArgb(25, 28, 34);
    static readonly Color Muted = Color.FromArgb(181, 190, 205);
    static readonly Color Blue = Color.FromArgb(63, 177, 255);
    readonly Label summary = new Label(), folder = new Label(), note = new Label();
    readonly Panel scroll = new Panel();
    readonly Button run, copy, browse;
    readonly Font bold, heading;
    string root;
    Report report;

    internal DoctorForm(string path)
    {
        root = path;
        Text = "Tablet Doctor  |  Graphic Tablet Tools";
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Canvas;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        bold = new Font(Font, FontStyle.Bold);
        heading = new Font("Segoe UI Semibold", 18);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        ClientSize = new Size(780, 606);
        MinimumSize = new Size(655, 425);
        Padding = new Padding(22, 14, 22, 16);

        var header = new Panel { Dock = DockStyle.Top, Height = 118, Width = ClientSize.Width - Padding.Horizontal };
        var mark = new Panel { BackColor = Blue, Bounds = new Rectangle(1, 5, 40, 40) };
        mark.Paint += delegate(object sender, PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.ScaleTransform(mark.Width / 40f, mark.Height / 40f);
            using (var line = new Pen(Canvas, 2.5f))
                g.DrawLines(line, new[] { new Point(5,21), new Point(12,21), new Point(16,12),
                    new Point(22,28), new Point(26,18), new Point(29,21), new Point(35,21) });
        };
        header.Controls.Add(mark);
        header.Controls.Add(new Label { Text = "Tablet Doctor", Font = heading, AutoSize = true, Location = new Point(51, 6) });
        summary.TextAlign = ContentAlignment.MiddleRight;
        summary.ForeColor = Blue;
        summary.Font = bold;
        Place(header, summary, 232, 7, 0, 38);
        folder.AutoEllipsis = true;
        folder.UseMnemonic = false;
        folder.TextAlign = ContentAlignment.MiddleLeft;
        folder.ForeColor = Muted;
        folder.AccessibleName = "Installation folder";
        Place(header, folder, 0, 62, 148, 36);
        browse = MakeButton("Choose folder", false);
        Place(header, browse, header.Width - 135, 62, 0, 36);
        browse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        browse.Click += delegate {
            using (var picker = new FolderBrowserDialog {
                Description = "Select the OneNote launcher folder", SelectedPath = root, ShowNewFolderButton = false })
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                root = picker.SelectedPath;
                Scan();
            }
        };

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 57, Width = ClientSize.Width - Padding.Horizontal };
        run = MakeButton("Run diagnostics", true);
        copy = MakeButton("Copy report", false);
        Place(footer, run, footer.Width - 162, 16, 0, 40);
        Place(footer, copy, footer.Width - 304, 16, 172, 40);
        run.Anchor = copy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        note.ForeColor = Muted;
        note.TextAlign = ContentAlignment.MiddleLeft;
        Place(footer, note, 0, 14, 316, 42);
        run.Click += delegate { Scan(); };
        copy.Click += delegate {
            try
            {
                Clipboard.SetText(report.ToString());
                note.Text = "Report copied without personal paths.";
            }
            catch (ExternalException) { note.Text = "Clipboard busy. Try copying again."; }
        };

        scroll.Dock = DockStyle.Fill;
        scroll.AutoScroll = true;
        scroll.BackColor = Surface;
        scroll.AccessibleName = "Diagnostic results";
        scroll.TabStop = true;
        Controls.AddRange(new Control[] { scroll, header, footer });
        AcceptButton = run;
        Shown += delegate { Scan(); };
    }

    static void Place(Panel parent, Control control, int x, int y, int right, int height)
    {
        control.SetBounds(x, y, parent.Width - x - right, height);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        parent.Controls.Add(control);
    }

    Button MakeButton(string label, bool primary)
    {
        var button = new Button {
            Text = label, FlatStyle = FlatStyle.Flat, Font = bold,
            BackColor = primary ? Blue : Color.FromArgb(43, 48, 58),
            ForeColor = primary ? Canvas : Color.White
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    async void Scan()
    {
        run.Enabled = copy.Enabled = browse.Enabled = false;
        folder.Text = root;
        summary.Text = "Checking setup...";
        note.Text = "Reading files and visible controls...";
        ClearRows();
        try
        {
            Report next = await Task.Run(() => Diagnostics.Run(root));
            if (IsDisposed) return;
            ShowReport(next);
        }
        catch (Exception)
        {
            if (IsDisposed) return;
            summary.Text = "Check interrupted";
            note.Text = "Check folder access and try again.";
        }
        finally
        {
            if (!IsDisposed) run.Enabled = browse.Enabled = true;
        }
    }

    void ClearRows()
    {
        while (scroll.Controls.Count > 0) scroll.Controls[0].Dispose();
        scroll.AutoScrollPosition = Point.Empty;
    }

    internal void ShowReport(Report next)
    {
        report = next;
        var table = new TableLayoutPanel {
            Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3,
            GrowStyle = TableLayoutPanelGrowStyle.AddRows, BackColor = Surface
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, TextRenderer.MeasureText("Not checked", bold).Width + 36));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        table.SuspendLayout();
        foreach (Finding row in report.Rows)
        {
            Color accent = row.State == Status.Pass ? Color.FromArgb(110, 223, 177)
                : row.State == Status.Review ? Color.FromArgb(255, 199, 105) : Muted;
            Color bg = table.Controls.Count % 6 == 0 ? Surface : Color.FromArgb(30, 34, 41);
            table.Controls.Add(Cell(row.Label, bold, accent, bg));
            table.Controls.Add(Cell(row.Name, bold, Color.White, bg));
            table.Controls.Add(Cell(row.Detail, Font, Muted, bg));
        }
        table.ResumeLayout();
        scroll.Controls.Add(table);
        summary.Text = report.Summary;
        note.Text = "Read-only checks  /  " + DateTime.Now.ToShortTimeString();
        copy.Enabled = true;
    }

    static Label Cell(string text, Font font, Color color, Color background)
    {
        return new Label {
            Text = text, Font = font, ForeColor = color, BackColor = background, UseMnemonic = false,
            AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty, Padding = new Padding(13, 11, 8, 11)
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { bold.Dispose(); heading.Dispose(); }
        base.Dispose(disposing);
    }
}
