using System;
using System.Drawing;
using System.IO;
using System.Threading;
using Action = OneNoteSelection.EraserAction;
using Target = OneNoteRibbon.Target;

internal static class Behavior
{
    static int checks;

    static void Check(bool passed, string scenario)
    {
        if (!passed) throw new Exception(scenario);
        ++checks;
    }

    static OneNoteGallery.GallerySnapshot Gallery(params string[] names)
    {
        int counter = 0;
        var gallery = new OneNoteGallery.GallerySnapshot();
        foreach (string name in names)
        {
            string kind = OneNoteGallery.FixedTool(name);
            int slot = OneNoteGallery.SlotNumber(kind, ref counter);
            gallery.Entries.Add(new OneNoteGallery.GalleryEntry(null, name, true, null, false, kind, slot));
        }
        return gallery;
    }

    static void TestSlots()
    {
        for (int i = 1; i <= 7; i++)
            Check(PenSlot.Parse("Pen Slot 0" + i) == i, "Pen Slot 0" + i);
        Check(PenSlot.Parse("Pen Slot 08") == 8 && PenSlot.Parse("PEN SLOT 12") == 12, "additional Pen Slots");
        Check(PenSlot.Parse(null) == 0, "missing name");
        for (int i = 1; i <= 7; i++)
            Check(PenSlot.Parse("Slot 0" + i) == 0, "reject old filename " + i);
        foreach (string name in new[] { "Slot 12", "slot 1", "SLOT 01", "Slot  2 ", "Pen Slots 01", "Pen Slot  3 ",
            "Slot 0", "01 Dark Blue", "Slot -1", "Slot 3a", "Slot 999999999999",
            "Pen Slot", "Pen Slot ", "Pen Slot 00", "Pen Slot -1", "Pen Slot 3a", "Pen Slot 999999999999", "Pen Slot01", "Pen Pen Slot 03" })
            Check(PenSlot.Parse(name) == 0, "reject " + name);

        var g = Gallery("Eraser", "Pen", "Text Pen", "Highlighter", "Laser Pointer", "Pen");
        Check(g.FindSlot(1).Name == "Pen" && g.FindSlot(2).Name == "Highlighter", "skip fixed tools");
        Check(g.FindSlot(3).Slot == 3 && g.FindSlot(4) == null, "duplicates and missing slots");
        Check(Gallery("Highlighter", "Pen").FindSlot(1).Name == "Highlighter", "reordered pens");
        Check(OneNoteSelection.EraserPress(false, false) == Action.Select, "normal erase");
        Check(OneNoteSelection.EraserPress(false, true) == Action.Select, "toggle erase");
        Check(OneNoteSelection.EraserPress(true, false) == Action.Stay, "stay erasing");
        Check(OneNoteSelection.EraserPress(true, true) == Action.Return, "return to pen");
        Check(OneNoteSelection.ReturnPen(g, 3).Slot == 3, "saved pen");
        Check(OneNoteSelection.ReturnPen(g, 99).Slot == 1, "deleted pen");
        Check(OneNoteSelection.ReturnPen(Gallery("Eraser"), 0) == null, "no pens");
        Check(OneNoteSession.WindowSessionKey(1, 2, new IntPtr(3)) !=
              OneNoteSession.WindowSessionKey(1, 2, new IntPtr(4)), "independent windows");
    }

    static void TestRibbon()
    {
        Check(!OneNoteWindow.IsDropdownClass("MsoCommandBar"), "floating ink toolbar allows tab navigation");
        Check(OneNoteWindow.IsDropdownClass("Net UI Tool Window"), "preserve open Draw flyout");
        Check(OneNoteWindow.IsDropdownClass("MsoCommandBarPopup"), "preserve open Office dropdown");
        Check(OneNoteRibbon.NarrowTabId("TabInk") == "TabDrawNarrow", "docked Draw tab");
        Check(OneNoteRibbon.NarrowTabId("TabView") == "TabViewNarrow", "docked View tab");
        Check(OneNoteRibbon.NarrowTabId("PanningHand") == null, "command is not a tab");
        Check(OneNoteRibbon.OverflowName(Target.DrawCommand) == "More Commands, Draw", "Draw overflow");
        Check(OneNoteRibbon.OverflowName(Target.View) == "More Commands, View", "View overflow");
        Check(OneNoteRibbon.OverflowName(Target.Pens) == null, "pens stay in their gallery");
        Check(!OneNoteRibbon.IsPensGroup("Pens", "InkToolbox", Target.DrawCommand),
            "Quick Access Pens must not block switching from Home to Draw");
        Check(OneNoteRibbon.IsPensGroup("Pens", "InkToolbox", Target.Pens), "Quick Access pens still available");
        Check(OneNoteRibbon.IsPensGroup("", "GroupInkPens", Target.DrawCommand), "legacy collapsed Pens group");
        Check(!OneNoteRibbon.IsPensGroup("Pens", "GroupInkPens", Target.View), "View ignores pen groups");
        Check(OneNoteRibbon.MenuLabel("PanningHand") == "Panning Hand", "ID-less hand toggle");
        Check(OneNoteRibbon.MenuLabel("SelectAndTypeMode") == "Select", "short selection label");
        Check(OneNoteRibbon.MenuLabel("LassoSelect") == "Lasso Select", "lasso toggle");
        Check(OneNoteRibbon.MenuLabel("PenInsertSpace") == "Insert Space", "space toggle");
        Check(OneNoteRibbon.MenuLabel("ZoomCurrent100") == "100%", "zoom menu item");
        Check(OneNoteRibbon.MenuLabel("Delete") == null, "no arbitrary menu label fallback");
    }

    static void TestInk()
    {
        // OneNote 16 fountain pen, 1 mm, solid Plum (record 5, editable slot 6).
        var record = new byte[] {
            7,0,0,0, 0xcc,0,0x66,0, 0xd6,0x6a,0x35,0x40, 0xd6,0x6a,0x35,0x40,
            0,0,0,0,0,0,0,0,0,0,0,0,0,0, 0x86,0xf2,0x86,0x69,0x1f,0x01,0x73,0x4a,
            0xb1,0x96,0xf1,0x04,0xac,0x76,0x2f,0x5b
        };
        var plum = Color.FromArgb(204, 0, 102);
        var nib = new PenPalette.Nib("Fountain Pen: Plum, 1 mm");
        Check(nib.Ink == plum && nib.Shape == PenIcons.fountain, "Office Plum without saved settings");
        Check(new PenPalette.Nib("Fountain Pen: Custom, 1 mm", record).Ink == plum, "saved RGB channel order");
        Check(new PenPalette.Nib("Fountain Pen: #00C4e1, 1 mm", record).Ink == Color.FromArgb(0,196,225),
            "custom hex overrides a stale record");
        Check(new PenPalette.Nib("Fountain Pen: Black, 1 mm", record).Ink == Color.Black,
            "named ink after a change");
        Check(new PenPalette.Nib("Pen: Custom, 1 mm", record).Ink == Color.SlateGray, "reordered tool");
        Check(new PenPalette.Nib("Pen: Plum, 1 mm", new byte[4]).Ink == plum, "short record fallback");
        Check(new PenPalette.Nib("Pen: Dark Gray, 1 mm").Ink == Color.FromArgb(51,51,51), "Office dark gray");
        record[4] = 0x33; record[5] = 0xcc; record[6] = 0xff;
        Check(new PenPalette.Nib("Fountain Pen: Light Blue, 1 mm", record).Ink == Color.FromArgb(51,204,255),
            "light blue from the current slot");
        record[30] ^= 1;
        Check(new PenPalette.Nib("Fountain Pen: Custom, 1 mm", record).Ink == Color.SlateGray,
            "unknown effect record is not solid");

        var wheel = new PenPalette.Wheel(new Point(200,200), new Rectangle(0,0,400,400), 1);
        var pens = new[] { nib, nib, nib, nib, nib, nib };
        // The sixth ink band is above and to the right of the hub.
        int x = wheel.Half + 54, y = wheel.Half - 42;
        using (var image = PenPalette.Render(wheel, pens))
            Check(image.GetPixel(x,y).ToArgb() == plum.ToArgb(), "opaque Plum on the wheel");
        foreach (string effect in new[] { "Ocean", "Galaxy", "Lava", "Rainbow", "Rose Gold", "Gold", "Silver", "Bronze" })
        {
            pens[5] = new PenPalette.Nib("Fountain Pen: " + effect + ", 1 mm", record);
            using (var image = PenPalette.Render(wheel, pens))
            {
                var a = image.GetPixel(x-4, y);
                var b = image.GetPixel(x, y);
                Check(a.A == 255 && b.A == 255 && a != b, effect + " gradient");
                if (effect == "Ocean") Check(b.G > b.R && b.B > b.R, "teal Ocean preview");
            }
        }
    }

    static void TestWheel()
    {
        Point center = new Point(200, 200);
        var screen = new Rectangle(0, 0, 400, 400);
        for (int i = 0; i < 6; ++i)
        {
            var wheel = new PenPalette.Wheel(center, screen, 1);
            double angle = (-90 - i * 60) * Math.PI / 180;
            Point target = new Point(200 + (int)(62 * Math.Cos(angle)), 200 + (int)(62 * Math.Sin(angle)));
            Check(wheel.Move(target, 0, 6) == 0 && wheel.Move(target, 71, 6) == 0, "hover delay");
            Check(wheel.Move(target, 72, 6) == i + 1, "counterclockwise slot");
            Check(wheel.Move(center, 73, 6) == 0 && wheel.Hot == 0, "center clears highlight");
            Check(wheel.Move(target, 200, i) == 0 && wheel.Hot == 0, "empty slot");
        }
        var edge = new PenPalette.Wheel(Point.Empty, screen, 1);
        Check(edge.Center.X >= edge.Half && edge.Center.Y >= edge.Half, "clamp to screen");
        Check(edge.Move(Point.Empty, 100, 6) == 0, "stationary pen");
        Check(!PenPalette.TimedOut(6000, 6) && PenPalette.TimedOut(6001, 6), "wheel timeout");
        Check(PenPalette.TimedOut(1501, 0), "empty wheel timeout");
        // A named event tests the same dismissal signal used by a second button press.
        bool created;
        using (var stop = new EventWaitHandle(false, EventResetMode.AutoReset, OneNoteSession.PenMenuDismissEvent, out created))
        {
            if (!created) throw new Exception("Close Pen Menu before testing.");
            OneNoteSession.DismissPenMenu();
            Check(stop.WaitOne(100), "dismiss event");
        }
    }

    static void TestDoctor(string root)
    {
        string missing = Path.Combine(root, Guid.NewGuid().ToString());
        var report = new Report();
        Check(Diagnostics.CheckFiles(report, missing) == null && report.Count(Status.Review) == 1 &&
              !Directory.Exists(missing) && !report.ToString().Contains(missing), "missing private folder");
        Directory.CreateDirectory(missing);
        report = new Report();
        Diagnostics.CheckFiles(report, missing);
        Check(report.ToString().Contains("[Review] Slots/Pen Slot 07.exe - Missing") &&
              report.ToString().Contains("[Review] Pair.txt - Missing"), "missing slot and pair");
        Check(new Launcher("Behavior.exe", "test", "2.0.0").Problem(root) != null, "wrong product");
        string build = Path.Combine(root, @"..\OneNote");
        Check(new Launcher("Eraser.exe", "onenote-eraser", "999.0.0").Problem(build).StartsWith("Version"),
              "different release");
        report = new Report();
        int[] pair = { 1, 2 };
        Diagnostics.CheckGallery(report, null, pair);
        Check(report.Count(Status.Unchecked) == 1 && report.Count(Status.Review) == 0, "hidden gallery");
        report = new Report();
        var gallery = Gallery("Private pen name", "Eraser", "Highlighter");
        Diagnostics.CheckGallery(report, gallery, pair);
        Check(report.ToString().Contains("[Pass] Editable slots - 2") &&
              report.ToString().Contains("[Pass] Switch Pens") && !report.ToString().Contains("Private pen"),
              "editable slots and private pen names");
        Check(report.ToString().Contains("[Not checked] Text Pen"), "unexposed fixed tool");
        report = new Report();
        Diagnostics.CheckGallery(report, gallery, new[] { 1, 3 });
        Check(report.ToString().Contains("[Review] Switch Pens"), "pair outside gallery");
        report = new Report();
        gallery.Entries.Add(new OneNoteGallery.GalleryEntry(null, "Pen", false, null, false, null, 3));
        Diagnostics.CheckGallery(report, gallery, new[] { 1, 3 });
        Check(report.ToString().Contains("[Review] Switch Pens - Disabled"), "disabled pair member");
    }

    public static void Main(string[] args)
    {
        TestSlots();
        TestRibbon();
        TestInk();
        TestWheel();
        TestDoctor(args[0]);
        string path = Path.Combine(args[0], "pair-test.txt");
        foreach (string bad in new[] { "", "1", "1 1", "1 0", "-2 4", "a 3", "1 2 3" })
        {
            File.WriteAllText(path, bad);
            Check(SwitchPens.ReadPair(path) == null, "invalid pair " + bad);
        }
        File.WriteAllText(path, "2,\t5");
        var pair = SwitchPens.ReadPair(path);
        Check(pair[0] == 2 && pair[1] == 5, "pair separators");
        var first = new OneNoteGallery.GalleryEntry(null, "Pen", true, null, true, null, 2);
        var second = new OneNoteGallery.GalleryEntry(null, "Brush", true, null, false, null, 5);
        Check(SwitchPens.Next(first, second) == second && SwitchPens.Next(second, first) == second, "alternate pair");
        uint pid;
        long ticks;
        Check(!OneNoteSession.TryGetOneNoteProcess(IntPtr.Zero, out pid, out ticks), "no foreground window");
        Console.WriteLine("{0} behavior checks passed", checks);
    }
}
