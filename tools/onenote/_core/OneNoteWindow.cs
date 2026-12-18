using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Automation;

public static class OneNoteWindow
{
    delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);

    [StructLayout(LayoutKind.Sequential)]
    struct GuiThreadInfo
    {
        public int size, flags;
        public IntPtr active, focus, capture, menuOwner, moveSize, caret;
        public int left, top, right, bottom;
    }
    [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint thread, ref GuiThreadInfo info);
    [DllImport("user32.dll")] static extern bool IsChild(IntPtr parent, IntPtr child);
    [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr handle);
    [DllImport("user32.dll")] static extern bool IsWindowEnabled(IntPtr handle);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr handle, uint command);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr handle, uint flags);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumWindowsProc proc, IntPtr lParam);
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr parent, EnumWindowsProc proc, IntPtr lParam);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern IntPtr FindWindowEx(IntPtr parent, IntPtr childAfter, string className, string windowTitle);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetClassName(IntPtr handle, StringBuilder name, int max);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetWindowText(IntPtr handle, StringBuilder text, int max);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern bool PostMessage(IntPtr handle, uint message, IntPtr key, IntPtr data);

    static string NativeClass(IntPtr handle)
    {
        if (handle == IntPtr.Zero) return String.Empty;
        var name = new StringBuilder(64);
        GetClassName(handle, name, name.Capacity);
        return name.ToString();
    }

    internal static string NativeText(IntPtr handle)
    {
        if (handle == IntPtr.Zero) return String.Empty;
        var text = new StringBuilder(64);
        GetWindowText(handle, text, text.Capacity);
        return text.ToString();
    }

    internal static AutomationElement SafeFromHandle(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return null;
        try { return AutomationElement.FromHandle(hwnd); }
        catch (ElementNotAvailableException) { return null; }
        catch (COMException) { return null; }
    }

    public static IntPtr GetWindowCapture(IntPtr window)
    {
        uint pid;
        uint thread = GetWindowThreadProcessId(window, out pid);
        if (thread == 0) return IntPtr.Zero;
        var info = new GuiThreadInfo { size = Marshal.SizeOf(typeof(GuiThreadInfo)) };
        return GetGUIThreadInfo(thread, ref info) ? info.capture : IntPtr.Zero;
    }

    static bool IsEnabledOneNoteFrame(IntPtr candidate, uint expectedPid)
    {
        if (candidate == IntPtr.Zero || !IsWindowEnabled(candidate)) return false;
        uint ownerPid;
        return GetWindowThreadProcessId(candidate, out ownerPid) != 0 &&
            ownerPid == expectedPid && NativeClass(candidate) == "Framework::CFrame";
    }

    // Resolve OneNote::DocumentCanvas, floating F11 ink toolbars, and Office
    // ribbon/group popups back to their enabled Framework::CFrame owner.
    public static IntPtr FrameFor(IntPtr handle)
    {
        if (handle == IntPtr.Zero) return IntPtr.Zero;
        string cls = NativeClass(handle);
        if (cls == "Framework::CFrame") return handle;
        if (cls == "#32770" || cls == "NUIDialog") return handle;

        uint pid;
        if (GetWindowThreadProcessId(handle, out pid) == 0) return handle;

        IntPtr rootOwner = GetAncestor(handle, 3); // GA_ROOTOWNER
        if (IsEnabledOneNoteFrame(rootOwner, pid)) return rootOwner;

        IntPtr cur = handle;
        for (int i = 0; i < 6; i++)
        {
            IntPtr next = GetWindow(cur, 4); // GW_OWNER
            if (next == IntPtr.Zero) next = GetAncestor(cur, 2); // GA_ROOT
            if (next == IntPtr.Zero || next == cur) break;
            if (IsEnabledOneNoteFrame(next, pid)) return next;
            cur = next;
        }
        return handle;
    }

    public static IntPtr ActiveFrame() { return FrameFor(GetForegroundWindow()); }

    public static bool WaitForFrame(IntPtr frame, int maxMs)
    {
        if (frame == IntPtr.Zero) return false;
        if (ActiveFrame() == frame) return true;
        int waited = 0;
        while (waited < maxMs)
        {
            Thread.Sleep(10);
            waited += 10;
            if (ActiveFrame() == frame) return true;
        }
        return ActiveFrame() == frame;
    }

    static IntPtr FindCanvasWindow(IntPtr frame)
    {
        IntPtr found = IntPtr.Zero;
        if (frame == IntPtr.Zero) return IntPtr.Zero;
        EnumChildWindows(frame, delegate(IntPtr h, IntPtr lParam) {
            if (IsWindowVisible(h) && NativeClass(h) == "OneNote::DocumentCanvas")
            {
                found = h;
                return false;
            }
            return true;
        }, IntPtr.Zero);
        if (found != IntPtr.Zero) return found;

        uint framePid;
        if (GetWindowThreadProcessId(frame, out framePid) == 0) return IntPtr.Zero;
        EnumWindows(delegate(IntPtr h, IntPtr lParam) {
            if (!IsWindowVisible(h)) return true;
            uint pid;
            if (GetWindowThreadProcessId(h, out pid) == 0 || pid != framePid) return true;
            if (NativeClass(h) == "OneNote::DocumentCanvas" && FrameFor(h) == frame)
            {
                found = h;
                return false;
            }
            return true;
        }, IntPtr.Zero);
        return found;
    }

    internal static List<IntPtr> FindOwnedPopupHwnds(IntPtr frame)
    {
        var result = new List<IntPtr>();
        uint framePid;
        if (frame == IntPtr.Zero || GetWindowThreadProcessId(frame, out framePid) == 0) return result;
        EnumWindows(delegate(IntPtr h, IntPtr lParam) {
            if (h == frame || !IsWindowVisible(h)) return true;
            uint pid;
            if (GetWindowThreadProcessId(h, out pid) == 0 || pid != framePid) return true;
            string cls = NativeClass(h);
            if (!IsDropdownClass(cls) && cls != "MsoCommandBar")
                return true;
            // Walk the full owner chain so nested dropdowns (e.g., Docked Draw -> Tools) are found.
            if (FrameFor(h) != frame) return true;
            result.Add(h);
            return true;
        }, IntPtr.Zero);
        return result;
    }

    public static List<AutomationElement> FindOwnedPopups(IntPtr frame)
    {
        var hwnds = FindOwnedPopupHwnds(frame);
        var result = new List<AutomationElement>(hwnds.Count);
        for (int i = 0; i < hwnds.Count; i++)
        {
            var el = SafeFromHandle(hwnds[i]);
            if (el != null) result.Add(el);
        }
        return result;
    }

    // The floating ink toolbar stays visible even when the ribbon is hidden.
    // Only a transient dropdown needs to block direct tab navigation.
    internal static bool IsDropdownClass(string name)
    {
        return name == "Net UI Tool Window" || name == "MsoCommandBarPopup";
    }

    internal static bool HasOpenDropdown(IntPtr frame)
    {
        foreach (IntPtr h in FindOwnedPopupHwnds(frame))
            if (IsDropdownClass(NativeClass(h))) return true;
        return false;
    }

    internal static bool RibbonHasFocus(IntPtr frame)
    {
        uint pid;
        uint thread = GetWindowThreadProcessId(frame, out pid);
        var info = new GuiThreadInfo { size = Marshal.SizeOf(typeof(GuiThreadInfo)) };
        return thread != 0 && GetGUIThreadInfo(thread, ref info) && NativeClass(info.focus) == "NetUIHWND";
    }

    // The exact focused page element is a fallback if Office ignores ribbon Escape.
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static AutomationElement SavePageFocus(IntPtr window)
    {
        uint pid;
        uint thread = GetWindowThreadProcessId(window, out pid);
        var info = new GuiThreadInfo { size = Marshal.SizeOf(typeof(GuiThreadInfo)) };
        if (thread == 0 || !GetGUIThreadInfo(thread, ref info) || window != ActiveFrame()
            || NativeClass(info.focus) != "OneNote::DocumentCanvas") return null;
        try
        {
            var e = AutomationElement.FocusedElement;
            if (e != null && e.Current.ProcessId == pid && e.Current.IsKeyboardFocusable &&
                (e.Current.ClassName == "OneNote::ContentOutline" || e.Current.ClassName == "OneNote::PageTitle"))
                return e;
        }
        catch (ElementNotAvailableException) { }
        catch (COMException) { }
        return null;
    }

    public static void ReturnToPage(IntPtr window, AutomationElement ribbon)
    {
        ReturnToPage(window, ribbon, null, true);
    }

    public static void ReturnToPage(IntPtr window, AutomationElement ribbon, AutomationElement page)
    {
        ReturnToPage(window, ribbon, page, true);
    }

    static bool TryFocusCanvas(IntPtr window, ref AutomationElement page)
    {
        if (page != null)
        {
            try { page.SetFocus(); page = null; return true; }
            catch (ElementNotAvailableException) { }
            catch (InvalidOperationException) { }
            catch (COMException) { }
            page = null;
        }

        IntPtr canvasHwnd = FindCanvasWindow(window);
        if (canvasHwnd != IntPtr.Zero)
        {
            var canvasEl = SafeFromHandle(canvasHwnd);
            if (canvasEl != null)
            {
                try { canvasEl.SetFocus(); return true; }
                catch (ElementNotAvailableException) { }
                catch (InvalidOperationException) { }
                catch (COMException) { }
            }
        }
        return false;
    }

    // Return keyboard focus to OneNote::DocumentCanvas directly without sending VK_ESCAPE
    // first (in OneNote, a stray Escape cancels Panning Hand / Lasso Select back to Type mode).
    public static void ReturnToPage(IntPtr window, AutomationElement ribbon, AutomationElement page, bool ribbonChanged)
    {
        if (window == IntPtr.Zero || !WaitForFrame(window, 120)) return;
        uint pid;
        uint thread = GetWindowThreadProcessId(window, out pid);
        if (thread == 0) return;

        var info = new GuiThreadInfo { size = Marshal.SizeOf(typeof(GuiThreadInfo)) };
        bool onCanvas = false;
        bool sentEscape = false;

        for (int n = 0; n < 6; n++)
        {
            if (n == 0)
            {
                Thread.Sleep(8);
            }
            else
            {
                int delay = onCanvas ? (ribbonChanged ? 12 : 8) : (ribbonChanged ? 22 : 16);
                Thread.Sleep(delay);
            }

            if (ActiveFrame() != window) return;

            IntPtr fg = GetForegroundWindow();
            string fgCls = NativeClass(fg);
            uint fgThread = GetWindowThreadProcessId(fg, out pid);
            bool hasInfo = fgThread != 0 && GetGUIThreadInfo(fgThread, ref info);
            if (!hasInfo) hasInfo = GetGUIThreadInfo(thread, ref info);

            IntPtr focus = hasInfo ? info.focus : IntPtr.Zero;
            string focusCls = NativeClass(focus);

            if (focusCls == "OneNote::DocumentCanvas" &&
                (fg == window || fgCls == "OneNote::DocumentCanvas"))
            {
                if (onCanvas) return;
                onCanvas = true;
                continue;
            }
            onCanvas = false;

            if (fg != window && fgCls != "OneNote::DocumentCanvas")
                SetForegroundWindow(window);

            // Always try direct canvas SetFocus first so VK_ESCAPE never cancels Panning Hand.
            if (n == 0 || focusCls != "NetUIHWND" || sentEscape || ribbonChanged)
            {
                if (TryFocusCanvas(window, ref page)) continue;
            }

            // Last-resort fallback only for a pinned Normal View ribbon child NetUIHWND
            // that ignored SetFocus(); never send Escape to closing Docked/F11 popups.
            if (!sentEscape && !ribbonChanged && focus != IntPtr.Zero &&
                focusCls == "NetUIHWND" && IsChild(window, focus))
            {
                sentEscape = true;
                const uint keyDown = 0x0100, keyUp = 0x0101;
                var escape = new IntPtr(0x1b);
                PostMessage(focus, keyDown, escape, new IntPtr(0x00010001));
                PostMessage(focus, keyUp, escape, new IntPtr(unchecked((int)0xc0010001)));
                continue;
            }

            TryFocusCanvas(window, ref page);
        }
    }
}
