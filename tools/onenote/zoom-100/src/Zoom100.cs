using System;
using System.Threading;
using System.Windows.Automation;

public static class Zoom100
{
    [MTAThread]
    public static int Main()
    {
        return ToolRunner.Run(delegate(IntPtr window, string sessionKey) {
            int status = 3;
            bool ribbonChanged;
            AutomationElement page;
            AutomationElement usedBar = null;
            OneNoteRibbon.WithRibbonSurface(window, true, OneNoteRibbon.Target.View,
                delegate(AutomationElement bar, bool temporary) {
                    var button = OneNoteRibbon.LocateCommandCached(bar, "ZoomCurrent100", window);
                    if (button == null) return false;
                    try
                    {
                        if (OneNoteWindow.ActiveFrame() != window) { status = 1; return true; }
                        if (!button.IsEnabled) { status = 4; return true; }
                        if (button.Invoke == null) { status = 5; return true; }
                        usedBar = bar;
                        button.Invoke.Invoke();
                        Thread.Sleep(60);
                        status = 0;
                        return true;
                    }
                    finally { OneNoteRibbon.SafeCollapse(button.Menu); }
                }, out ribbonChanged, out page);
            if (ribbonChanged || usedBar != null)
                OneNoteWindow.ReturnToPage(window, usedBar, page, true);
            return OneNoteWindow.ActiveFrame() == window ? status : 1;
        });
    }
}
