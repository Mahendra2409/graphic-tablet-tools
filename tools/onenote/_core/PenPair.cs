using System;
using System.IO;

internal static class PenPair
{
    internal static int[] Read(string file)
    {
        string[] values = File.ReadAllText(file).Split(new char[]{' ', ',', '\t', '\r', '\n'},
                                                       StringSplitOptions.RemoveEmptyEntries);
        int a, b;
        if (values.Length != 2 || !int.TryParse(values[0], out a) || !int.TryParse(values[1], out b)
            || a <= 0 || b <= 0 || a == b) return null;
        return new int[]{a,b};
    }
}
