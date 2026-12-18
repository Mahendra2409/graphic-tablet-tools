using System;

internal static class ToolRunner
{
    internal delegate int WindowAction(IntPtr window, string sessionKey);

    // Every non-menu launcher uses the same foreground check and per-window lock.
    internal static int Run(WindowAction action)
    {
        try
        {
            IntPtr hwnd = OneNoteWindow.GetForegroundWindow();
            uint pid;
            long started;
            if (!OneNoteSession.TryGetOneNoteProcess(hwnd, out pid, out started)) return 1;
            OneNoteSession.DismissPenMenu();
            IntPtr window = OneNoteWindow.FrameFor(hwnd);
            string sessionKey = OneNoteSession.WindowSessionKey(pid, started, window);
            return OneNoteSession.WithWindowLock(sessionKey, 1200, delegate() {
                if (!OneNoteWindow.WaitForFrame(window, 120)) return 1;
                return action(window, sessionKey);
            });
        }
        catch (Exception) { return 6; }
    }
}
