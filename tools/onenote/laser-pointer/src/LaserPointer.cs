using System;

public static class LaserPointer
{
    [MTAThread]
    public static int Main()
    {
        return OneNoteSelection.SelectTool("Laser Pointer");
    }
}
