// Six hover targets shared by the Draw ribbon, Full Page View, and Dock to Desktop.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Forms;
using Microsoft.Win32;
using Timer = System.Windows.Forms.Timer;

public sealed class PenPalette : NativeWindow, IDisposable
{
    // OneNote 16 stores a zero-based record for each Draw tool. Read once per
    // wheel, never while hovering or reacquiring a slot for selection.
    static byte[][] ReadSavedPens()
    {
        var pens = new byte[6][];
        try
        {
            using (var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Office\16.0\OneNote\InkToolboxPens"))
            {
                if (key != null)
                    for (int i = 0; i < pens.Length; i++)
                        pens[i] = key.GetValue(i.ToString()) as byte[];
            }
        }
        catch (System.Security.SecurityException) { }
        catch (UnauthorizedAccessException) { }
        catch (System.IO.IOException) { }
        return pens;
    }

    public sealed class Nib
    {
        public readonly Point[][] Shape;
        public readonly Color Ink;
        readonly Color[] effect;
        internal AutomationElement Bar;
        internal SelectionItemPattern Selection;
        internal bool IsEnabled;
        internal bool IsSelected;
        internal int HiddenSlot;

        public Nib(string name) : this(name, null) { }

        internal Nib(string name, byte[] saved)
        {
            // English Draw labels, e.g. "Fountain Pen: Pink, 1 mm".
            int colon = name.IndexOf(':');
            string type = colon < 0 ? "" : name.Substring(0, colon).Trim();
            switch (type)
            {
                case "Highlighter": Shape = PenIcons.highlighter; break;
                case "Fountain Pen": Shape = PenIcons.fountain; break;
                case "Brush Pen": Shape = PenIcons.brush; break;
                case "Pencil": Shape = PenIcons.pencil; break;
                default: Shape = PenIcons.pen; break;
            }
            string label = name.Substring(colon + 1).Split(',')[0].Replace(" ", "").ToLowerInvariant();
            effect = EffectColors(label);
            Ink = effect == null ? InkColor(label, type, saved) : effect[effect.Length / 2];
        }

        // Only decode the observed solid-ink layout. The last 16 bytes identify
        // the ink effect. A different record type may belong to a reordered pen.
        static readonly Guid SolidInk = new Guid("6986f286-011f-4a73-b196-f104ac762f5b");

        static Color SavedColor(string type, byte[] data)
        {
            if (data == null || data.Length != 46 || data[7] != 0) return Color.Empty;
            int kind;
            switch (type)
            {
                case "Pen": kind = 0; break;
                case "Highlighter": kind = 2; break;
                case "Fountain Pen": kind = 7; break;
                case "Brush Pen": kind = 8; break;
                default: return Color.Empty;
            }
            if (BitConverter.ToInt32(data, 0) != kind) return Color.Empty;
            byte[] id = new byte[16];
            Array.Copy(data, 30, id, 0, id.Length);
            if (new Guid(id) != SolidInk) return Color.Empty;
            return Color.FromArgb(data[4], data[5], data[6]);
        }

        static Color InkColor(string label, string type, byte[] saved)
        {
            // Explicit live values and unambiguous Office names win even if
            // OneNote has not yet persisted a change to the gallery.
            int rgb;
            if (label.Length == 7 && label[0] == '#' && int.TryParse(label.Substring(1),
                System.Globalization.NumberStyles.HexNumber, null, out rgb))
                return Color.FromArgb(unchecked((int)0xff000000) | rgb);
            switch (label)
            {
                case "black": return Color.Black;
                case "plum": return Color.FromArgb(204,0,102);
                case "darkgrey":
                case "darkgray": return Color.FromArgb(51,51,51);
                case "darkblue": return Color.FromArgb(0,79,139);
                case "grey":
                case "gray": return Color.FromArgb(132,147,152);
                case "red": return Color.FromArgb(231,18,37);
                case "orange": return Color.FromArgb(254,170,58);
                case "yellow": return Color.FromArgb(255,252,0);
                case "pink": return Color.FromArgb(255,0,102);
                case "green": return Color.FromArgb(0,140,58);
            }
            Color exact = SavedColor(type, saved);
            if (!exact.IsEmpty) return exact;
            if (label == "lightblue") return Color.FromArgb(51,204,255);
            Color c = Color.FromName(label);
            return c.IsKnownColor && c.A == 255 ? c : Color.SlateGray;
        }

        // Small diagonal previews of the Draw effects. A single RGB value
        // loses both the dark and the bright parts of these swatches.
        static Color[] EffectColors(string label)
        {
            switch (label.Replace("effect", "").Replace("ink", ""))
            {
                case "ocean": return Colors(0x002828, 0x26b7ad, 0x003536, 0x108881, 0x001f24);
                case "lava": return Colors(0x230606, 0xd82312, 0x340006, 0xab0804, 0x200002);
                case "galaxy": return Colors(0x422764, 0x6055a3, 0x448baa, 0x95d598, 0xffeca1);
                case "rainbow": return Colors(0xe92635, 0xffac23, 0xffeb47, 0x39b75e, 0x299de6, 0x983cbe);
                case "rosegold": return Colors(0xc88277, 0xffded1, 0xde9c97);
                case "gold": return Colors(0xb8800a, 0xffdf60, 0xcc9620);
                case "silver": return Colors(0x899bb6, 0xeaf1ff, 0x9eaec7);
                case "bronze": return Colors(0x8e4b23, 0xeeac6e, 0xa3582c);
                default: return null;
            }
        }

        static Color[] Colors(params int[] rgb)
        {
            return Array.ConvertAll(rgb, value => Color.FromArgb(unchecked((int)0xff000000) | value));
        }

        internal Brush InkBrush()
        {
            if (effect == null) return new SolidBrush(Ink);
            var stops = new float[effect.Length];
            for (int i = 0; i < stops.Length; i++) stops[i] = (float)i / (stops.Length - 1);
            return new LinearGradientBrush(new Point(12, 0), new Point(36, 22), effect[0], effect[1]) {
                InterpolationColors = new ColorBlend { Colors = effect, Positions = stops },
                WrapMode = WrapMode.TileFlipXY
            };
        }
    }

    public static Nib[] ReadPens(IntPtr window)
    {
        var slots = new Nib[0];
        OneNoteRibbon.WithDrawSurface(window, true, delegate(AutomationElement bar, bool temporary) {
            var found = ReadBar(bar, true);
            if (found.Length == 0) return false;
            slots = found;
            if (temporary)
            {
                for (int i = 0; i < slots.Length; i++) slots[i].HiddenSlot = i + 1;
            }
            return true;
        });
        return slots;
    }

    static Nib[] ReadBar(AutomationElement container, bool preview = false)
    {
        var snapshot = OneNoteGallery.ReadGallery(container);
        if (snapshot == null) return new Nib[0];
        var saved = preview ? ReadSavedPens() : null;
        var result = new List<Nib>(6);
        for (int i = 0; i < snapshot.Entries.Count; i++)
        {
            var entry = snapshot.Entries[i];
            if (entry.FixedKind != null) continue;
            result.Add(new Nib(entry.Name, saved == null ? null : saved[entry.Slot - 1]) {
                Bar = container,
                Selection = entry.Selection,
                IsEnabled = entry.IsEnabled,
                IsSelected = entry.IsSelected
            });
            if (result.Count == 6) break;
        }
        return result.ToArray();
    }

    static int SelectNib(IntPtr window, Nib nib, bool temporary, out bool didSwitch)
    {
        didSwitch = false;
        if (nib == null || !nib.IsEnabled || nib.Selection == null) return 5;
        if (!nib.Selection.Current.IsSelected)
        {
            if (OneNoteWindow.ActiveFrame() != window) return 1;
            if (!OneNoteSelection.SelectAndCheck(nib.Selection, temporary)) return 5;
            didSwitch = true;
        }
        return 0;
    }

    public static int Choose(IntPtr window, string sessionKey, Nib nib, int slotNumber)
    {
        return OneNoteSession.WithWindowLock(sessionKey, 1200, delegate() {
            if (!OneNoteWindow.WaitForFrame(window, 120)) return 1;
            AutomationElement usedBar = nib.Bar;
            AutomationElement savedPage = null;
            bool ribbonChanged = false;
            bool didSwitch = false;
            int status = 4;

            try
            {
                if (nib.HiddenSlot == 0 && nib.Selection != null)
                {
                    try
                    {
                        status = SelectNib(window, nib, false, out didSwitch);
                        if (status == 0) OneNoteSession.SaveLastPenSlot(sessionKey, slotNumber);
                        return status;
                    }
                    catch (ElementNotAvailableException) { }
                    catch (COMException) { }
                    // Fall through to reacquire if OneNote collapsed or refreshed the ribbon.
                }

                int targetSlot = nib.HiddenSlot > 0 ? nib.HiddenSlot : slotNumber;
                OneNoteRibbon.WithDrawSurface(window, true, delegate(AutomationElement bar, bool temporary) {
                    var fresh = ReadBar(bar);
                    if (fresh.Length < targetSlot) return false;
                    usedBar = bar;
                    try
                    {
                        status = SelectNib(window, fresh[targetSlot - 1], temporary, out didSwitch);
                        if (status == 0) OneNoteSession.SaveLastPenSlot(sessionKey, targetSlot);
                    }
                    catch (ElementNotAvailableException) { status = 4; }
                    catch (COMException) { status = 4; }
                    return true;
                }, out ribbonChanged, out savedPage);
                return status;
            }
            finally
            {
                if (didSwitch || ribbonChanged)
                    OneNoteWindow.ReturnToPage(window, usedBar, savedPage, ribbonChanged);
            }
        });
    }

    public sealed class Wheel
    {
        // Screen angles increase clockwise. The slots count the other way from twelve.
        static readonly int[] Order = { 1, 6, 5, 4, 3, 2 };
        public const float Start = -120, Step = 60, Outer = 87, Inner = 38;
        public readonly float Scale;
        public readonly int Half;
        public readonly Point Center;
        readonly Point launch;
        bool entering;
        Point aim;
        public int Hot { get; private set; }
        long since;

        public Wheel(Point origin, Rectangle work, float scale)
        {
            launch = origin;
            int limit = (Math.Min(work.Width, work.Height) - 1) / 2;
            Half = Math.Min(limit, (int)Math.Ceiling((Outer + 3) * scale));
            Scale = Math.Min(scale, Half / (Outer + 3));
            Center = new Point(
                Math.Max(work.Left + Half, Math.Min(origin.X, work.Right - 1 - Half)),
                Math.Max(work.Top + Half, Math.Min(origin.Y, work.Bottom - 1 - Half)));
            entering = Distance(launch, Center) >= Inner - 8;
        }

        double Distance(Point a, Point b)
        {
            double x = a.X - b.X, y = a.Y - b.Y;
            return Math.Sqrt(x*x + y*y) / Scale;
        }

        public int Slot(int sector) { return Order[sector]; }

        public int Move(Point p, long now, int count)
        {
            double radius = Distance(p, Center);
            double angle = (Math.Atan2(p.Y-Center.Y, p.X-Center.X) * 180 / Math.PI - Start + 360) % 360;
            int slot = radius < Inner ? 0 : Slot((int)(angle / Step));

            // At an edge the cursor can start on a pen. Ignore jitter and transit
            // across the ring. Entering the hub restores the normal outward gesture.
            if (entering)
            {
                if (radius < Inner) entering = false;
                else if (radius > Outer || Distance(p, launch) < 6) slot = 0;
                else if (Distance(p, aim) > 6) { aim = p; since = now; }
            }
            if (slot > count) slot = 0;
            if (slot != Hot || radius < Inner + 8) since = now;
            Hot = slot;
            return now - since >= 72 ? Hot : 0;
        }
    }

    static PointF Polar(float r, float degrees)
    {
        double a = degrees * Math.PI / 180;
        return new PointF((float)Math.Cos(a)*r, (float)Math.Sin(a)*r);
    }
    static RectangleF Circle(float r) { return new RectangleF(-r,-r,2*r,2*r); }

    public static Bitmap Render(Wheel w, Nib[] pens)
    {
        int size = 2*w.Half + 1;
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(bmp))
        using (var line = new Pen(Color.FromArgb(210, 0, 84, 162), 1f))
        using (var outline = new SolidBrush(Color.FromArgb(20,35,49)))
        using (var metal = new SolidBrush(Color.FromArgb(239,242,244)))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(w.Half, w.Half);
            g.ScaleTransform(w.Scale, w.Scale);
            if (pens.Length == 0)
            {
                using (var font = new Font("Segoe UI", 13, FontStyle.Regular, GraphicsUnit.Pixel))
                {
                    g.FillRectangle(outline, -56, -13, 112, 26);
                    g.DrawString("Show pen tools", font, Brushes.White, -46, -9);
                }
                return bmp;
            }

            g.DrawEllipse(line, Circle(22));
            g.DrawEllipse(line, Circle(Wheel.Inner));
            g.DrawEllipse(line, Circle(Wheel.Outer));
            for (int k = 0; k < 6; k++)
            {
                float a = Wheel.Start + k*Wheel.Step;
                g.DrawLine(line, Polar(Wheel.Inner, a), Polar(Wheel.Outer, a));
                int slot = w.Slot(k);
                if (slot > pens.Length) continue;
                if (slot == w.Hot)
                {
                    using (var sector = new GraphicsPath())
                    using (var tint = new SolidBrush(Color.FromArgb(45, 19, 131, 228)))
                    using (var rim = new Pen(line.Color, 2.5f))
                    {
                        sector.AddArc(Circle(Wheel.Outer), a, Wheel.Step);
                        sector.AddArc(Circle(Wheel.Inner), a+Wheel.Step, -Wheel.Step);
                        sector.CloseFigure();
                        g.FillPath(tint, sector);
                        g.DrawArc(rim, Circle(Wheel.Outer-1), a, Wheel.Step);
                    }
                }

                Nib nib = pens[slot-1];
                PointF at = Polar((Wheel.Inner + Wheel.Outer)/2, a+Wheel.Step/2);
                var saved = g.Save();
                g.TranslateTransform(at.X, at.Y);
                g.ScaleTransform(.5f, .5f);
                g.TranslateTransform(-24,-32);
                g.FillPolygon(outline, nib.Shape[0]);
                using (var ink = nib.InkBrush()) g.FillPolygon(ink, nib.Shape[1]);
                g.FillPolygon(metal, nib.Shape[2]);
                g.Restore(saved);
            }
        }
        return bmp;
    }

    static readonly int[] MouseKeys = { 0x01, 0x02, 0x04, 0x05, 0x06 };

    const int WM_INPUT = 0x00FF;
    const uint RID_INPUT = 0x10000003;
    const uint RIDI_PREPARSEDDATA = 0x20000005;
    const uint RIDEV_REMOVE = 0x00000001;
    const uint RIDEV_PAGEONLY = 0x00000020;
    const uint RIDEV_INPUTSINK = 0x00000100;
    const uint RIM_TYPEMOUSE = 0;
    const uint RIM_TYPEHID = 2;
    const uint HIDP_STATUS_SUCCESS = 0x00110000;
    const ushort HID_USAGE_PAGE_GENERIC = 0x01;
    const ushort HID_USAGE_GENERIC_MOUSE = 0x02;
    const ushort HID_USAGE_PAGE_DIGITIZER = 0x0D;
    const ushort HID_USAGE_DIGITIZER_TIP_SWITCH = 0x42;
    const ushort HID_USAGE_DIGITIZER_ERASER = 0x45;
    const ushort HID_USAGE_DIGITIZER_TABLET_PICK = 0x46;

    [StructLayout(LayoutKind.Sequential)]
    struct RawInputDevice
    {
        public ushort UsagePage;
        public ushort Usage;
        public uint Flags;
        public IntPtr Target;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct RawInputHeader
    {
        public uint Type;
        public uint Size;
        public IntPtr Device;
        public IntPtr WParam;
    }

    static readonly int RawHeaderSize = Marshal.SizeOf(typeof(RawInputHeader));

    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
    [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint numDevices, uint cbSize);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr hRawInput, uint uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);
    [DllImport("user32.dll", EntryPoint = "GetRawInputDeviceInfoW")]
    static extern uint GetRawInputDeviceInfo(IntPtr hDevice, uint uiCommand, IntPtr pData, ref uint pcbSize);
    [DllImport("hid.dll")]
    static extern uint HidP_GetUsages(int reportType, ushort usagePage, ushort linkCollection,
        [Out] ushort[] usageList, ref uint usageLength, IntPtr preparsedData, IntPtr report, uint reportLength);

    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [StructLayout(LayoutKind.Sequential)]
    struct NativeRect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out NativeRect rect);
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point point);
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Point point, uint flags);
    [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr monitor, int type, out uint x, out uint y);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("user32.dll")]
    static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dest, ref Point pos, ref Size size,
        IntPtr source, ref Point offset, int key, ref int blend, int flags);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr window, int command);

    readonly IntPtr target;
    readonly uint appId;
    readonly EventWaitHandle dismiss;
    readonly Nib[] pens;
    readonly Wheel wheel;
    readonly Stopwatch elapsed = new Stopwatch();
    readonly bool[] keyWasDown = new bool[256];
    readonly IntPtr initialCapture;
    readonly List<RawInputDevice> registeredRawDevices = new List<RawInputDevice>();
    readonly Dictionary<IntPtr, IntPtr> preparsedCache = new Dictionary<IntPtr, IntPtr>();
    readonly ushort[] hidUsages = new ushort[32];
    IntPtr rawBuffer = IntPtr.Zero;
    uint rawBufferCapacity;
    bool rawInputArmed;
    bool cancelledByInput;
    int chosen;

    PenPalette(IntPtr window, uint pid, Point point, Nib[] slots, EventWaitHandle stop)
    {
        target = window;
        appId = pid;
        pens = slots;
        dismiss = stop;
        initialCapture = OneNoteWindow.GetWindowCapture(window);
        uint x, y;
        float scale = GetDpiForMonitor(MonitorFromPoint(point, 2), 0, out x, out y) == 0 ? x/96f : 1;

        // Intersect with monitor Bounds (not WorkingArea) so Dock-to-Desktop AppBars
        // are not excluded from the wheel's clamping area.
        Screen scr = Screen.FromPoint(point);
        Rectangle area = scr.WorkingArea;
        NativeRect bounds;
        if (GetWindowRect(window, out bounds))
        {
            Rectangle frame = Rectangle.FromLTRB(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
            Rectangle inside = Rectangle.Intersect(scr.Bounds, frame);
            if (inside.Contains(point) && inside.Width >= 120 && inside.Height >= 120) area = inside;
        }
        wheel = new Wheel(point, area, scale);
        CreateHandle(new CreateParams {
            Parent = target, // A popup owned by this OneNote frame, never globally topmost.
            Style = unchecked((int)0x80000000), // WS_POPUP
            ExStyle = 0x08000000 | 0x00000080 | 0x00080000 | 0x00000020 // NOACTIVATE, TOOLWINDOW, LAYERED, TRANSPARENT
        });
        RegisterRawInput();
    }

    void TryRegisterRaw(ushort usagePage, ushort usage, uint flags)
    {
        if (Handle == IntPtr.Zero) return;
        var dev = new RawInputDevice { UsagePage = usagePage, Usage = usage, Flags = flags, Target = Handle };
        if (RegisterRawInputDevices(new[] { dev }, 1, (uint)Marshal.SizeOf(typeof(RawInputDevice))))
            registeredRawDevices.Add(dev);
    }

    // Observe Windows Ink HID digitizer pen/touch contact and mouse clicks read-only
    // via WM_INPUT + RIDEV_INPUTSINK without blocking or hooking OneNote's ink stream.
    void RegisterRawInput()
    {
        int before = registeredRawDevices.Count;
        TryRegisterRaw(HID_USAGE_PAGE_DIGITIZER, 0x00, RIDEV_PAGEONLY | RIDEV_INPUTSINK);
        if (registeredRawDevices.Count == before)
        {
            TryRegisterRaw(HID_USAGE_PAGE_DIGITIZER, 0x02, RIDEV_INPUTSINK); // Pen
            TryRegisterRaw(HID_USAGE_PAGE_DIGITIZER, 0x01, RIDEV_INPUTSINK); // Digitizer
            TryRegisterRaw(HID_USAGE_PAGE_DIGITIZER, 0x04, RIDEV_INPUTSINK); // Touch Screen
        }
        TryRegisterRaw(HID_USAGE_PAGE_GENERIC, HID_USAGE_GENERIC_MOUSE, RIDEV_INPUTSINK);
    }

    void UnregisterRawInput()
    {
        if (registeredRawDevices.Count == 0) return;
        uint cb = (uint)Marshal.SizeOf(typeof(RawInputDevice));
        foreach (var dev in registeredRawDevices)
        {
            uint removeFlags = RIDEV_REMOVE | (dev.Flags & RIDEV_PAGEONLY);
            var off = new RawInputDevice { UsagePage = dev.UsagePage, Usage = dev.Usage, Flags = removeFlags, Target = IntPtr.Zero };
            RegisterRawInputDevices(new[] { off }, 1, cb);
        }
        registeredRawDevices.Clear();
    }

    IntPtr GetPreparsedData(IntPtr hDevice)
    {
        IntPtr cached;
        if (preparsedCache.TryGetValue(hDevice, out cached)) return cached;
        uint size = 0;
        if (GetRawInputDeviceInfo(hDevice, RIDI_PREPARSEDDATA, IntPtr.Zero, ref size) != 0 ||
            size == 0 || size > 1048576)
        {
            preparsedCache[hDevice] = IntPtr.Zero;
            return IntPtr.Zero;
        }
        IntPtr mem = Marshal.AllocHGlobal((int)size);
        if (GetRawInputDeviceInfo(hDevice, RIDI_PREPARSEDDATA, mem, ref size) == unchecked((uint)-1))
        {
            Marshal.FreeHGlobal(mem);
            preparsedCache[hDevice] = IntPtr.Zero;
            return IntPtr.Zero;
        }
        preparsedCache[hDevice] = mem;
        return mem;
    }

    bool HandleRawInput(IntPtr hRawInput)
    {
        if (!rawInputArmed || cancelledByInput) return false;
        uint size = 0;
        if (GetRawInputData(hRawInput, RID_INPUT, IntPtr.Zero, ref size, (uint)RawHeaderSize) != 0 ||
            size < (uint)RawHeaderSize || size > 65536) return false;

        if (size > rawBufferCapacity)
        {
            if (rawBuffer != IntPtr.Zero) Marshal.FreeHGlobal(rawBuffer);
            rawBuffer = Marshal.AllocHGlobal((int)size);
            rawBufferCapacity = size;
        }
        if (GetRawInputData(hRawInput, RID_INPUT, rawBuffer, ref size, (uint)RawHeaderSize) != size) return false;

        uint type = (uint)Marshal.ReadInt32(rawBuffer, 0);
        if (type == RIM_TYPEMOUSE)
        {
            if (size < (uint)(RawHeaderSize + 6)) return false;
            ushort btnFlags = (ushort)Marshal.ReadInt16(rawBuffer, RawHeaderSize + 4);
            // Any mouse button down (Left, Right, Middle, X1, X2).
            return (btnFlags & 0x0155) != 0;
        }

        if (type == RIM_TYPEHID)
        {
            if (size < (uint)(RawHeaderSize + 8)) return false;
            IntPtr hDevice = Marshal.ReadIntPtr(rawBuffer, 8);
            int dwSizeHid = Marshal.ReadInt32(rawBuffer, RawHeaderSize);
            int dwCount = Marshal.ReadInt32(rawBuffer, RawHeaderSize + 4);
            if (dwSizeHid <= 0 || dwCount <= 0 || RawHeaderSize + 8 + (long)dwSizeHid * dwCount > size) return false;

            IntPtr preparsed = GetPreparsedData(hDevice);
            if (preparsed == IntPtr.Zero) return false;

            long baseAddr = rawBuffer.ToInt64() + RawHeaderSize + 8;
            for (int i = 0; i < dwCount; i++)
            {
                IntPtr report = new IntPtr(baseAddr + (long)i * dwSizeHid);
                uint count = (uint)hidUsages.Length;
                if (HidP_GetUsages(0, HID_USAGE_PAGE_DIGITIZER, 0, hidUsages, ref count,
                    preparsed, report, (uint)dwSizeHid) == HIDP_STATUS_SUCCESS)
                {
                    for (int u = 0; u < (int)count; u++)
                    {
                        ushort usage = hidUsages[u];
                        if (usage == HID_USAGE_DIGITIZER_TIP_SWITCH ||
                            usage == HID_USAGE_DIGITIZER_ERASER ||
                            usage == HID_USAGE_DIGITIZER_TABLET_PICK)
                            return true;
                    }
                }
            }
        }
        return false;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_INPUT && HandleRawInput(m.LParam))
        {
            cancelledByInput = true;
            chosen = 0;
            if (Handle != IntPtr.Zero) ShowWindow(Handle, 0); // SW_HIDE immediately
            Application.ExitThread();
            return;
        }
        base.WndProc(ref m);
    }

    void SnapshotInputState()
    {
        // Flush any stale GetAsyncKeyState low-bits and record keys already held at launch
        // so releasing a launch modifier does not falsely cancel the menu.
        for (int vk = 0x08; vk <= 0xFE; vk++)
        {
            short state = GetAsyncKeyState(vk);
            keyWasDown[vk] = (state & 0x8000) != 0;
        }
    }

    bool UserStartedOtherAction()
    {
        // 1. Legacy mouse click / non-Windows-Ink stylus contact.
        if (Control.MouseButtons != MouseButtons.None) return true;
        for (int i = 0; i < MouseKeys.Length; i++)
        {
            if ((GetAsyncKeyState(MouseKeys[i]) & 0x8000) != 0) return true;
        }

        // 2. Canvas pointer capture acquired.
        IntPtr capture = OneNoteWindow.GetWindowCapture(target);
        if (capture != IntPtr.Zero && capture != initialCapture) return true;

        // 3. Any new keyboard key press (e.g., Huion button mapped to Undo, F11, etc.).
        for (int vk = 0x08; vk <= 0xFE; vk++)
        {
            short state = GetAsyncKeyState(vk);
            bool down = (state & 0x8000) != 0;
            bool pressedSince = (state & 0x0001) != 0;
            if (!keyWasDown[vk] && (down || pressedSince)) return true;
            keyWasDown[vk] = down;
        }
        return false;
    }

    int Run()
    {
        if (!PaintWheel()) return 0;
        SnapshotInputState();
        rawInputArmed = true;
        ShowWindow(Handle, 4); // SW_SHOWNOACTIVATE
        using (var timer = new Timer { Interval = 16 })
        {
            timer.Tick += Poll;
            elapsed.Start();
            timer.Start();
            Application.Run();
        }
        return cancelledByInput ? 0 : chosen;
    }

    public void Dispose()
    {
        rawInputArmed = false;
        UnregisterRawInput();
        if (Handle != IntPtr.Zero) DestroyHandle();
        if (rawBuffer != IntPtr.Zero) { Marshal.FreeHGlobal(rawBuffer); rawBuffer = IntPtr.Zero; }
        foreach (var kv in preparsedCache)
            if (kv.Value != IntPtr.Zero) Marshal.FreeHGlobal(kv.Value);
        preparsedCache.Clear();
    }

    // No input hooks, cursor movement, global topmost window or background service.
    void Poll(object sender, EventArgs e)
    {
        if (cancelledByInput)
        {
            chosen = 0;
            Application.ExitThread();
            return;
        }
        long now = elapsed.ElapsedMilliseconds;
        Point p = Cursor.Position;
        uint pid;
        if (Handle == IntPtr.Zero || dismiss.WaitOne(0) || OneNoteWindow.ActiveFrame() != target ||
            TimedOut(now, pens.Length) || UserStartedOtherAction() ||
            GetWindowThreadProcessId(WindowFromPoint(p), out pid) == 0 || pid != appId)
        {
            chosen = 0;
            Application.ExitThread();
            return;
        }
        int old = wheel.Hot;
        chosen = wheel.Move(p, now, pens.Length);
        if (chosen != 0 || (old != wheel.Hot && !PaintWheel())) Application.ExitThread();
    }

    // Send just this small transparent bitmap to Windows, only on a highlight change.
    bool PaintWheel()
    {
        using (var image = Render(wheel, pens))
        {
            var pos = new Point(wheel.Center.X-wheel.Half, wheel.Center.Y-wheel.Half);
            var size = image.Size;
            var zero = Point.Empty;
            int blend = 0x01ff0000; // AC_SRC_OVER, full opacity, per-pixel alpha
            IntPtr dc = CreateCompatibleDC(IntPtr.Zero);
            IntPtr bitmap = image.GetHbitmap(Color.FromArgb(0));
            IntPtr old = SelectObject(dc, bitmap);
            try
            {
                return UpdateLayeredWindow(Handle, IntPtr.Zero, ref pos, ref size, dc, ref zero, 0, ref blend, 2);
            }
            finally
            {
                SelectObject(dc, old);
                DeleteObject(bitmap);
                DeleteDC(dc);
            }
        }
    }

    internal static bool TimedOut(long elapsedMs, int count)
    {
        return elapsedMs > (count == 0 ? 1500 : 6000);
    }

    [STAThread]
    public static int Main()
    {
        try
        {
            SetProcessDpiAwarenessContext(new IntPtr(-4));
            IntPtr window = OneNoteWindow.ActiveFrame();
            uint pid;
            long startedTicks;
            if (!OneNoteSession.TryGetOneNoteProcess(window, out pid, out startedTicks)) return 1;
            string sessionKey = OneNoteSession.WindowSessionKey(pid, startedTicks, window);

            bool created;
            using (var stop = new EventWaitHandle(false, EventResetMode.AutoReset, OneNoteSession.PenMenuDismissEvent, out created))
            {
                if (!created) { stop.Set(); return 0; }
                Point origin = Cursor.Position;
                var pens = ReadPens(window);
                if (stop.WaitOne(0) || !OneNoteWindow.WaitForFrame(window, 150)) return 0;
                int slot;
                using (var menu = new PenPalette(window, pid, origin, pens, stop))
                    slot = menu.Run();
                if (slot == 0 || stop.WaitOne(0) || !OneNoteWindow.WaitForFrame(window, 150)) return 0;
                return Choose(window, sessionKey, pens[slot - 1], slot);
            }
        }
        catch (Exception) { return 6; } // OneNote closed or changed its ribbon during the gesture.
    }
}
