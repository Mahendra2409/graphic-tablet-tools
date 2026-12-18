using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public static class OneNoteSession
{
    public const string PenMenuDismissEvent = @"Local\HuionOneNote.PenPalette";

    public delegate int LockedAction();

    const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr OpenEvent(uint desiredAccess, bool inheritHandle, string name);
    [DllImport("kernel32.dll")]
    static extern bool SetEvent(IntPtr handle);
    [DllImport("kernel32.dll")]
    static extern bool CloseHandle(IntPtr handle);
    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, uint processId);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool QueryFullProcessImageName(IntPtr hProcess, uint flags, StringBuilder exeName, ref uint size);
    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GetProcessTimes(IntPtr hProcess, out long creation, out long exit, out long kernel, out long user);

    // Signal an open Pen Menu wheel to close immediately without throwing CLR exceptions.
    public static void DismissPenMenu()
    {
        const uint EVENT_MODIFY_STATE = 0x0002;
        IntPtr ev = OpenEvent(EVENT_MODIFY_STATE, false, PenMenuDismissEvent);
        if (ev != IntPtr.Zero)
        {
            try { SetEvent(ev); }
            finally { CloseHandle(ev); }
        }
    }

    // Direct Win32 process check avoids loading/JITting System.Diagnostics.Process.
    public static bool TryGetOneNoteProcess(IntPtr hwnd, out uint pid, out long startedTicks)
    {
        pid = 0;
        startedTicks = 0;
        if (hwnd == IntPtr.Zero || OneNoteWindow.GetWindowThreadProcessId(hwnd, out pid) == 0) return false;
        IntPtr proc = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
        if (proc == IntPtr.Zero) return false;
        try
        {
            var path = new StringBuilder(512);
            uint cap = (uint)path.Capacity;
            if (!QueryFullProcessImageName(proc, 0, path, ref cap) || cap == 0) return false;
            string full = path.ToString();
            int slash = full.LastIndexOf('\\');
            string exe = slash >= 0 ? full.Substring(slash + 1) : full;
            if (!exe.Equals("ONENOTE.EXE", StringComparison.OrdinalIgnoreCase)) return false;

            long creation, exit, kernel, user;
            if (GetProcessTimes(proc, out creation, out exit, out kernel, out user))
                startedTicks = creation;
            return true;
        }
        finally
        {
            CloseHandle(proc);
        }
    }

    public static string WindowSessionKey(uint pid, long startedTicks, IntPtr frame)
    {
        return "HuionOneNote-" + pid + "-" + startedTicks + "-" + frame.ToInt64();
    }

    // Serialize rapid consecutive button presses (separate .exe processes) on the same window.
    public static int WithWindowLock(string sessionKey, int timeoutMs, LockedAction action)
    {
        using (var gate = new Mutex(false, @"Local\" + sessionKey + "-Lock"))
        {
            bool acquired = false;
            try
            {
                acquired = gate.WaitOne(timeoutMs);
                if (!acquired) return 7;
            }
            catch (AbandonedMutexException) { acquired = true; }
            try { return action(); }
            finally
            {
                if (acquired)
                {
                    try { gate.ReleaseMutex(); }
                    catch (ApplicationException) { }
                }
            }
        }
    }

    static string LastPenPath(string sessionKey)
    {
        return Path.Combine(Path.GetTempPath(), sessionKey + "-LastPen.txt");
    }

    public static void SaveLastPenSlot(string sessionKey, int slot)
    {
        if (String.IsNullOrEmpty(sessionKey) || slot <= 0) return;
        try { File.WriteAllText(LastPenPath(sessionKey), slot.ToString(System.Globalization.CultureInfo.InvariantCulture)); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    public static int LoadLastPenSlot(string sessionKey)
    {
        if (String.IsNullOrEmpty(sessionKey)) return 0;
        try
        {
            string path = LastPenPath(sessionKey);
            int saved;
            if (File.Exists(path) && int.TryParse(File.ReadAllText(path).Trim(), out saved) && saved > 0)
                return saved;
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return 0;
    }
}
