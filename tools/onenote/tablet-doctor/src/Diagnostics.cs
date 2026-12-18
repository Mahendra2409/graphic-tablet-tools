using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

internal sealed class Launcher
{
    internal readonly string Path, Product, Version;

    internal Launcher(string path, string product, string version)
    {
        Path = path;
        Product = product;
        Version = version;
    }

    internal string Problem(string root)
    {
        string file = System.IO.Path.Combine(root, Path);
        if (!File.Exists(file)) return "Missing or inaccessible";
        try
        {
            FileVersionInfo info = FileVersionInfo.GetVersionInfo(file);
            if (info.ProductName != Product) return "Wrong or unrecognized executable";
            if (info.ProductVersion != Version) return "Version differs from " + Version;
            return null;
        }
        catch (Exception) { return "Cannot read version"; }
    }
}

internal enum Status { Pass, Review, Unchecked }

internal sealed class Finding
{
    internal readonly Status State;
    internal readonly string Name, Detail;
    internal string Label
    {
        get { return State == Status.Unchecked ? "Not checked" : State.ToString(); }
    }

    internal Finding(Status state, string name, string detail)
    {
        State = state;
        Name = name;
        Detail = detail;
    }
}

internal sealed class Report
{
    internal readonly List<Finding> Rows = new List<Finding>();

    internal void Add(Status state, string name, string detail)
    {
        Rows.Add(new Finding(state, name, detail));
    }

    internal int Count(Status state)
    {
        return Rows.FindAll(r => r.State == state).Count;
    }

    internal string Summary
    {
        get
        {
            return String.Format("{0} passed   /   {1} to review   /   {2} not checked",
                Count(Status.Pass), Count(Status.Review), Count(Status.Unchecked));
        }
    }

    // Only controlled labels, expected relative paths and numbers enter the report.
    // Never include window titles, raw file contents, paths from the user or exceptions.
    public override string ToString()
    {
        var text = new StringBuilder();
        text.AppendLine("Tablet Doctor " + System.Windows.Forms.Application.ProductVersion +
                        " | OneNote suite reference " + DoctorCatalog.Suite);
        text.AppendLine(Summary);
        foreach (Finding row in Rows)
            text.AppendLine("[" + row.Label + "] " + row.Name + " - " + row.Detail);
        return text.ToString();
    }
}

internal static class Diagnostics
{
    internal static Report Run(string root)
    {
        var result = new Report();
        int[] pair = CheckFiles(result, root);
        try
        {
            bool running = Running("HuionTablet") || Running("HuionTabletCore");
            result.Add(running ? Status.Pass : Status.Review, "HuionTablet", running
                ? "Process detected. Test physical keys separately."
                : "No Huion process found. Start HuionTablet if you use it.");
        }
        catch (Exception) { result.Add(Status.Unchecked, "HuionTablet", "Could not inspect running processes."); }

        // A blocked Office UI Automation provider must not hang the form or lose file results.
        if (Interlocked.Exchange(ref probing, 1) != 0)
        {
            result.Add(Status.Unchecked, "OneNote", "A previous ribbon check is still waiting for OneNote.");
            return result;
        }
        var live = new Report();
        var probe = Task.Run(delegate {
            try { InspectOneNote(live, pair); }
            catch (Exception) { live.Add(Status.Unchecked, "OneNote", "Window unavailable. Reopen Draw and retry."); }
            finally { Interlocked.Exchange(ref probing, 0); }
        });
        if (probe.Wait(8000)) result.Rows.AddRange(live.Rows);
        else result.Add(Status.Unchecked, "OneNote", "No response in 8 seconds. Check for open dialogs and retry.");
        return result;
    }

    static int probing;

    static bool Running(string name)
    {
        var processes = Process.GetProcessesByName(name);
        foreach (var process in processes) process.Dispose();
        return processes.Length != 0;
    }

    internal static int[] CheckFiles(Report report, string root)
    {
        if (!Directory.Exists(root))
        {
            report.Add(Status.Review, "Install folder", "Missing or inaccessible. Choose the folder containing the launchers.");
            report.Add(Status.Unchecked, "Pair.txt", "Choose a readable installation first.");
            return null;
        }

        int matched = 0, slots = 0, matchedSlots = 0;
        var issues = new List<Finding>();
        foreach (Launcher launcher in DoctorCatalog.Launchers)
        {
            bool slot = launcher.Product == "onenote-pen-slots";
            if (slot) slots++;
            string problem = launcher.Problem(root);
            if (problem == null)
            {
                matched++;
                if (slot) matchedSlots++;
            }
            else issues.Add(new Finding(Status.Review, launcher.Path, problem + ". Check the matching package."));
        }
        report.Add(issues.Count == 0 ? Status.Pass : Status.Review, "Launchers",
            String.Format("{0}/{1} match suite {2} by product and version.", matched, DoctorCatalog.Launchers.Length, DoctorCatalog.Suite));
        report.Add(matchedSlots == slots ? Status.Pass : Status.Review, "Pen Slots",
            String.Format("{0}/{1} matching launchers in Slots.", matchedSlots, slots));
        report.Rows.AddRange(issues);

        string file = Path.Combine(root, "Pair.txt");
        try
        {
            if (!File.Exists(file))
                report.Add(Status.Review, "Pair.txt", "Missing or inaccessible. Place it beside Switch Pens.exe.");
            else
            {
                int[] pair = new FileInfo(file).Length > 65536 ? null : PenPair.Read(file);
                if (pair == null)
                    report.Add(Status.Review, "Pair.txt", "Use two different positive slot numbers, such as 1 3.");
                else report.Add(Status.Pass, "Pair.txt", "Switch Pens is set to slots " + pair[0] + " and " + pair[1] + ".");
                return pair;
            }
        }
        catch (Exception) { report.Add(Status.Review, "Pair.txt", "Could not read settings. Check file access."); }
        return null;
    }

    static void InspectOneNote(Report report, int[] pair)
    {
        IntPtr window = IntPtr.Zero;
        var processes = Process.GetProcessesByName("ONENOTE");
        try
        {
            foreach (var process in processes)
            {
                window = process.MainWindowHandle;
                if (window != IntPtr.Zero) break;
            }
        }
        finally { foreach (var process in processes) process.Dispose(); }

        if (window == IntPtr.Zero)
        {
            report.Add(Status.Unchecked, "OneNote desktop", "Open desktop OneNote, expand Draw and run diagnostics again.");
            return;
        }
        report.Add(Status.Pass, "OneNote desktop", "Found an open desktop window.");
        var ribbon = OneNoteRibbon.FindMainRibbon(OneNoteWindow.SafeFromHandle(window));
        if (ribbon == null)
        {
            report.Add(Status.Unchecked, "Ribbon", "Expand the ribbon in a normal window and retry.");
            return;
        }
        report.Add(Status.Pass, "Ribbon", "Main ribbon accessible.");
        CheckGallery(report, OneNoteGallery.ReadGallery(ribbon), pair);

        // The two-argument lookup never expands overflow menus or switches tabs.
        var commands = new Dictionary<string, string> {
            { "LassoSelect", "Lasso Select" }, { "SelectAndTypeMode", "Select and Type" },
            { "PanningHand", "Panning Hand" }, { "PenInsertSpace", "Insert Space" },
            { "ZoomCurrent100", "Zoom 100" }
        };
        foreach (var command in commands)
        {
            var entry = OneNoteRibbon.LocateCommandCached(ribbon, command.Key);
            CheckControl(report, command.Value, entry == null ? (bool?)null : entry.IsEnabled,
                         command.Key == "ZoomCurrent100" ? "View" : "Draw");
        }
    }

    static void CheckControl(Report report, string name, bool? enabled, string tab)
    {
        if (!enabled.HasValue)
            report.Add(Status.Unchecked, name, "Not exposed. Expand " + tab + " or widen OneNote and retry.");
        else if (!enabled.Value)
            report.Add(Status.Review, name, "Disabled. Try an editable page.");
        else report.Add(Status.Pass, name, "Available and enabled.");
    }

    internal static void CheckGallery(Report report, OneNoteGallery.GallerySnapshot gallery, int[] pair)
    {
        if (gallery == null)
        {
            report.Add(Status.Unchecked, "Pens gallery", "Expand Draw to check editable slots, fixed tools and the pen pair.");
            return;
        }
        int count = gallery.Entries.FindAll(e => e.Slot > 0).Count;
        report.Add(count == 0 ? Status.Review : Status.Pass, "Editable slots",
            count + " visible. " + (count == 0 ? "Add a pen in Draw." : "Highlighters count as slots."));
        if (pair != null)
        {
            var first = gallery.FindSlot(pair[0]);
            var second = gallery.FindSlot(pair[1]);
            if (first == null || second == null)
                report.Add(Status.Review, "Switch Pens", "A configured slot is absent. Check Draw order and Pair.txt.");
            else CheckControl(report, "Switch Pens", first.IsEnabled && second.IsEnabled, "Draw");
        }
        foreach (string name in new[] { "Eraser", "Text Pen", "Laser Pointer" })
        {
            var entry = gallery.FindFixed(name);
            CheckControl(report, name, entry == null ? (bool?)null : entry.IsEnabled, "Draw");
        }
    }
}
