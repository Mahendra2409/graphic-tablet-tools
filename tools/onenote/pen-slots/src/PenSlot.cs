using System;
using System.Globalization;
using System.IO;
using System.Reflection;

public static class PenSlot
{
    internal static int Parse(string name)
    {
        const string prefix = "Pen Slot ";
        if (String.IsNullOrEmpty(name) || !name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return 0;

        int slot;
        return int.TryParse(name.Substring(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out slot)
            && slot > 0 ? slot : 0;
    }

    [MTAThread]
    public static int Main()
    {
        int slot = Parse(Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().Location));
        return slot == 0 ? 2 : OneNoteSelection.SelectTool(slot.ToString(CultureInfo.InvariantCulture));
    }
}
