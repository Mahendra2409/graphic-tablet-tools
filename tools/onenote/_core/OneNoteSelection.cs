using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;

public static class OneNoteSelection
{
    // Confirm selection cleanly with 0 ms sleep when Office commits synchronously,
    // and fast 5 ms polling otherwise. Treats post-Select popup auto-dismiss as committed.
    public static bool SelectAndCheck(SelectionItemPattern control, bool verify)
    {
        if (control == null) return false;
        control.Select();
        if (!verify) return true;
        for (int i = 0; i < 14; i++)
        {
            try
            {
                if (control.Current.IsSelected) return true;
            }
            catch (ElementNotAvailableException) { return true; }
            catch (COMException) { return true; }
            Thread.Sleep(5);
        }
        try { return control.Current.IsSelected; }
        catch (ElementNotAvailableException) { return true; }
        catch (COMException) { return true; }
    }

    // Confirm toggle commit before collapsing temporary F11 / Docked popups.
    public static bool ToggleAndCheck(TogglePattern control, bool verify)
    {
        return ToggleAndCheck(control, verify, null);
    }

    static bool ToggleAndCheck(TogglePattern control, bool verify, ExpandCollapsePattern menu)
    {
        if (control == null) return false;
        control.Toggle();
        if (!verify) return true;
        for (int i = 0; i < 16; i++)
        {
            try
            {
                if (control.Current.ToggleState == ToggleState.On) return true;
                // Office can leave a stale Off/Indeterminate item after committing
                // a menu toggle. Only accept dismissal of the exact menu we used.
                if (menu != null && menu.Current.ExpandCollapseState == ExpandCollapseState.Collapsed) return true;
            }
            catch (ElementNotAvailableException) { return true; }
            catch (COMException) { return true; }
            Thread.Sleep(5);
        }
        try { return control.Current.ToggleState == ToggleState.On; }
        catch (ElementNotAvailableException) { return true; }
        catch (COMException) { return true; }
    }

    internal static OneNoteGallery.GalleryEntry ReturnPen(OneNoteGallery.GallerySnapshot snapshot, int saved)
    {
        return snapshot.FindSlot(saved) ?? snapshot.FindSlot(1);
    }

    internal enum EraserAction { Select, Stay, Return }

    internal static EraserAction EraserPress(bool selected, bool allowReturn)
    {
        if (!selected) return EraserAction.Select;
        return allowReturn ? EraserAction.Return : EraserAction.Stay;
    }

    static int UseEraser(string sessionKey, OneNoteGallery.GallerySnapshot snapshot, bool allowReturn,
        out bool didSwitch)
    {
        didSwitch = false;
        var eraser = snapshot.Eraser;
        if (eraser == null || !eraser.IsEnabled) return 4;
        if (eraser.Selection == null) return 5;

        EraserAction action = EraserPress(eraser.IsSelected, allowReturn);
        if (action == EraserAction.Select)
        {
            // Switch first so the user sees Eraser immediately; write saved pen slot after.
            bool ok = SelectAndCheck(eraser.Selection, true);
            if (!ok) return 5;
            didSwitch = true;
            if (snapshot.ActiveSlot > 0) OneNoteSession.SaveLastPenSlot(sessionKey, snapshot.ActiveSlot);
            return 0;
        }

        // A second normal Eraser press keeps erasing with zero extra work.
        if (action == EraserAction.Stay) return 0;

        int saved = OneNoteSession.LoadLastPenSlot(sessionKey);
        OneNoteGallery.GalleryEntry pen = ReturnPen(snapshot, saved);
        if (pen == null || !pen.IsEnabled) return 4;
        if (pen.Selection == null) return 5;

        if (!SelectAndCheck(pen.Selection, true)) return 5;
        didSwitch = true;
        if (pen.Slot != saved) OneNoteSession.SaveLastPenSlot(sessionKey, pen.Slot);
        return 0;
    }

    internal static int SelectTool(string key)
    {
        if (String.IsNullOrEmpty(key)) return 2;
        return ToolRunner.Run(delegate(IntPtr hwnd, string sessionKey) {
            AutomationElement usedBar = null;
            int status = 4;
            bool didSwitch = false;
            bool usedMenu = false;
            bool isCommandKey = key.StartsWith("#", StringComparison.Ordinal);
            string commandId = isCommandKey ? key.Substring(1) : null;
            int requestedSlot = 0;
            bool isSlotKey = !isCommandKey && int.TryParse(key, out requestedSlot);

            bool ribbonChanged;
            AutomationElement savedPage;
            bool found = OneNoteRibbon.WithDrawSurface(hwnd, false, isCommandKey, delegate(AutomationElement bar, bool temporary) {
                if (OneNoteWindow.ActiveFrame() != hwnd) { status = 1; return true; }
                if (isCommandKey)
                {
                    var cmd = OneNoteRibbon.LocateCommandCached(bar, commandId, hwnd);
                    if (cmd == null) return false;
                    usedBar = bar;
                    usedMenu = cmd.Menu != null;
                    try
                    {
                        if (OneNoteWindow.ActiveFrame() != hwnd) { status = 1; return true; }
                        if (!cmd.IsEnabled) { status = 4; return true; }
                        status = ActivateCommand(cmd, temporary || usedMenu, commandId == "PenInsertSpace", out didSwitch);
                    }
                    catch (ElementNotAvailableException) { status = 4; }
                    catch (COMException) { status = 4; }
                    finally { OneNoteRibbon.SafeCollapse(cmd.Menu); }
                    return true;
                }

                var snapshot = OneNoteGallery.ReadGallery(bar);
                if (snapshot == null) return false;
                if (OneNoteWindow.ActiveFrame() != hwnd) { status = 1; return true; }
                usedBar = bar;

                if (key == "Eraser" || key == "Pen/Eraser")
                {
                    if (snapshot.Eraser == null) return false;
                    try { status = UseEraser(sessionKey, snapshot, key == "Pen/Eraser", out didSwitch); }
                    catch (ElementNotAvailableException) { status = 4; }
                    catch (COMException) { status = 4; }
                    return true;
                }

                OneNoteGallery.GalleryEntry entry = isSlotKey ? snapshot.FindSlot(requestedSlot) : snapshot.FindFixed(key);
                if (entry == null) return false;
                if (!entry.IsEnabled) { status = 4; return true; }
                if (entry.Selection == null) { status = 5; return true; }

                try
                {
                    if (!entry.IsSelected)
                    {
                        if (!SelectAndCheck(entry.Selection, temporary)) { status = 5; return true; }
                        didSwitch = true;
                    }
                    if (entry.Slot > 0) OneNoteSession.SaveLastPenSlot(sessionKey, entry.Slot);
                    status = 0;
                }
                catch (ElementNotAvailableException) { status = 4; }
                catch (COMException) { status = 4; }
                return true;
            }, out ribbonChanged, out savedPage);

            if (didSwitch || ribbonChanged || usedMenu)
                OneNoteWindow.ReturnToPage(hwnd, usedBar, savedPage, ribbonChanged || usedMenu);
            if (OneNoteWindow.ActiveFrame() != hwnd) return 1;
            if (usedMenu && status == 0 && OneNoteWindow.RibbonHasFocus(hwnd)) return 5;
            return found ? status : 4;
        });
    }

    static int ActivateCommand(OneNoteRibbon.CommandEntry cmd, bool temporary, bool toggleOnly, out bool didSwitch)
    {
        didSwitch = false;
        if (!toggleOnly && cmd.Selection != null)
        {
            if (!cmd.IsSelected)
            {
                if (!SelectAndCheck(cmd.Selection, temporary)) return 5;
                didSwitch = true;
            }
            return 0;
        }
        if (cmd.Toggle != null)
        {
            if (cmd.ToggleState != ToggleState.On)
            {
                if (!ToggleAndCheck(cmd.Toggle, temporary, cmd.Menu)) return 5;
                didSwitch = true;
            }
            return 0;
        }
        if (cmd.Invoke == null) return 5;
        cmd.Invoke.Invoke();
        if (temporary) Thread.Sleep(25);
        didSwitch = true;
        return 0;
    }
}
