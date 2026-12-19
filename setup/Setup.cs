using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;

internal static class Setup
{
    [STAThread]
    static int Main(string[] args)
    {
        if (args.Length != 0)
        {
            if (args.Length != 2 || args[0] != "--install-to") return 2;
            try { Install(args[1]); return 0; }
            catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (var window = new SetupWindow()) Application.Run(window);
        return 0;
    }

    static void CheckPath(string path)
    {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Choose an installation folder without links or junctions. " + path);
    }

    internal static void Install(string path)
    {
        if (String.IsNullOrWhiteSpace(path) || path.Length < 3 || path[1] != ':' ||
            (path[2] != '\\' && path[2] != '/'))
            throw new IOException("Choose a full folder path on a local drive.");
        string root = Path.GetFullPath(path).TrimEnd('\\');
        if (root.Length <= 2) throw new IOException("Choose a folder inside the drive.");
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("suite.zip"))
        using (var sha = SHA256.Create())
        {
            if (stream == null || BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "") != Package.Hash)
                throw new InvalidDataException("The embedded package is damaged. Download Setup again.");
            stream.Position = 0;
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
                InstallFiles(archive, root);
        }
    }

    // Stage every file on the destination volume before changing any launcher.
    // Install only the outputs declared by the build, never arbitrary ZIP paths.
    static void InstallFiles(ZipArchive archive, string root)
    {
        Directory.CreateDirectory(root);
        CheckPath(root);
        string slots = Path.Combine(root, "Slots");
        Directory.CreateDirectory(slots);
        CheckPath(slots);
        string work = Path.Combine(root, ".setup-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        var pending = new List<string>();
        var changed = new Stack<string>();
        bool keepBackup = false;
        try
        {
            foreach (string name in Package.Files)
            {
                string target = Path.Combine(root, name);
                if (Directory.Exists(target)) throw new IOException("A folder occupies " + target);
                if (File.Exists(target))
                {
                    if (name == "Pair.txt") continue;
                    CheckPath(target);
                }
                string alias;
                var entry = archive.GetEntry(Package.Aliases.TryGetValue(name, out alias) ? alias : name);
                if (entry == null) throw new InvalidDataException("Missing package file " + name);
                using (var input = entry.Open())
                using (var output = File.Create(Path.Combine(work, pending.Count + ".new")))
                    input.CopyTo(output);
                pending.Add(target);
            }
            foreach (string target in pending)
            {
                string file = Path.Combine(work, changed.Count + ".new");
                string backup = Path.Combine(work, changed.Count + ".old");
                if (File.Exists(target) && Path.GetFileName(target) != "Pair.txt")
                    File.Replace(file, target, backup);
                else
                    File.Move(file, target);
                changed.Push(target);
            }
        }
        catch (Exception failure)
        {
            while (changed.Count > 0)
            {
                string target = changed.Pop();
                string backup = Path.Combine(work, changed.Count + ".old");
                try
                {
                    if (File.Exists(backup)) File.Replace(backup, target, null);
                    else File.Delete(target);
                }
                catch (IOException) { keepBackup = true; }
                catch (UnauthorizedAccessException) { keepBackup = true; }
            }
            if (keepBackup) throw new IOException(failure.Message + "\nRecovery files remain in " + work);
            throw;
        }
        finally
        {
            if (!keepBackup)
            {
                try { Directory.Delete(work, true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}

internal sealed class SetupWindow : Form
{
    readonly TextBox destination = new TextBox();
    readonly Button install = new Button();
    readonly Button browse = new Button();
    readonly Button cancel = new Button();
    readonly Label status = new Label();

    internal SetupWindow()
    {
        Text = "Graphic Tablet Tools Setup";
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(544, 326);
        BackColor = Color.White;
        var accent = Color.FromArgb(0, 98, 102);
        var title = new Label { Text = "OneNote tools", Font = new Font(Font.FontFamily, 19, FontStyle.Bold),
                                ForeColor = accent, AutoSize = true, Location = new Point(20, 16) };
        var summary = new Label { Text = "Version " + Package.Version + "   /   18 launchers, including Tablet Doctor",
                                  AutoSize = true, Location = new Point(24, 61) };
        var label = new Label { Text = "Install folder", AutoSize = true, Location = new Point(24, 107) };
        destination.Text = Package.Root;
        destination.SetBounds(26, 134, 389, 30);
        browse.Text = "Browse...";
        browse.SetBounds(424, 131, 94, 32);
        browse.Click += delegate {
            using (var picker = new FolderBrowserDialog { Description = "Choose the OneNote tools folder",
                                                           SelectedPath = destination.Text })
                if (picker.ShowDialog(this) == DialogResult.OK) destination.Text = picker.SelectedPath;
        };
        status.SetBounds(23, 176, 497, 81);
        status.Text = "Close Tablet Doctor and Pen Menu before updating. Setup replaces the tool files and keeps your existing Pair.txt settings.";
        install.Text = "Install";
        install.BackColor = accent;
        install.ForeColor = Color.White;
        install.FlatStyle = FlatStyle.Flat;
        install.SetBounds(396, 265, 122, 38);
        install.Click += InstallClick;
        cancel.Text = "Cancel";
        cancel.SetBounds(284, 265, 102, 38);
        cancel.DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { title, summary, label, destination, browse, status, install, cancel });
        AcceptButton = install;
        CancelButton = cancel;
        ActiveControl = install;
    }

    void InstallClick(object sender, EventArgs args)
    {
        try
        {
            UseWaitCursor = true;
            Setup.Install(destination.Text.Trim());
            destination.ReadOnly = true;
            browse.Enabled = false;
            cancel.Visible = false;
            status.Text = "Installation complete. Open Tablet Doctor.exe in this folder to check your setup, then test a button in OneNote.";
            install.Text = "Finish";
            install.Click -= InstallClick;
            install.Click += delegate { Close(); };
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.Message + "\n\nClose any running tools or choose a writable folder and try again.",
                            "Setup could not finish", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { UseWaitCursor = false; }
    }
}
