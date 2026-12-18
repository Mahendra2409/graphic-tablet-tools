using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Automation;

public static class SwitchPens
{
    public static int[] ReadPair(string file)
    {
        return PenPair.Read(file);
    }

    internal static OneNoteGallery.GalleryEntry Next(OneNoteGallery.GalleryEntry first, OneNoteGallery.GalleryEntry second)
    {
        return first.IsSelected ? second : first;
    }

    [MTAThread]
    public static int Main()
    {
        return ToolRunner.Run(delegate(IntPtr window, string sessionKey) {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pair.txt");
            if (!File.Exists(file)) return 2;
            int[] pair = ReadPair(file);
            if (pair == null) return 2;
            AutomationElement usedBar = null;
            int status = 4;
            bool didSwitch = false;
            bool ribbonChanged;
            AutomationElement savedPage;
            bool found = OneNoteRibbon.WithDrawSurface(window, false, false, delegate(AutomationElement bar, bool temporary) {
                var snapshot = OneNoteGallery.ReadGallery(bar);
                if (snapshot == null) return false;
                var a = snapshot.FindSlot(pair[0]);
                var b = snapshot.FindSlot(pair[1]);
                if (a == null || b == null) return false;
                usedBar = bar;

                if (!a.IsEnabled || !b.IsEnabled) { status = 4; return true; }
                var chosen = Next(a, b);
                if (chosen.Selection == null) { status = 5; return true; }
                if (OneNoteWindow.ActiveFrame() != window) { status = 1; return true; }

                try
                {
                    if (!OneNoteSelection.SelectAndCheck(chosen.Selection, temporary)) { status = 5; return true; }
                    didSwitch = true;
                    OneNoteSession.SaveLastPenSlot(sessionKey, chosen.Slot);
                    status = 0;
                }
                catch (ElementNotAvailableException) { status = 4; }
                catch (COMException) { status = 4; }
                return true;
            }, out ribbonChanged, out savedPage);

            if (didSwitch || ribbonChanged)
                OneNoteWindow.ReturnToPage(window, usedBar, savedPage, ribbonChanged);
            return found ? status : 4;
        });
    }
}
