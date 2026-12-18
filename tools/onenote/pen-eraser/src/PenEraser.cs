using System;

public static class PenEraser
{
    [MTAThread]
    public static int Main()
    {
        return OneNoteSelection.SelectTool("Pen/Eraser");
    }
}
