using System;
using System.Globalization;
using System.IO;
using System.Reflection;

public static class PenSlot
{
    internal static int Parse(string name)
    {
        int slot;
        if (!String.IsNullOrEmpty(name) && name.StartsWith("Slot ", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(name.Substring(5).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out slot)
            && slot > 0) return slot;
        return 0;
    }

    [MTAThread]
    public static int Main()
    {
        int slot = Parse(Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().Location));
        return slot == 0 ? 2 : OneNoteSelection.SelectTool(slot.ToString(CultureInfo.InvariantCulture));
    }
}
