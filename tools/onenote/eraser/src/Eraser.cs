using System;

public static class Eraser
{
    [MTAThread]
    public static int Main()
    {
        return OneNoteSelection.SelectTool("Eraser");
    }
}
