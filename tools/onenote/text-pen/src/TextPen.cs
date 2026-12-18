using System;

public static class TextPen
{
    [MTAThread]
    public static int Main()
    {
        return OneNoteSelection.SelectTool("Text Pen");
    }
}
