using System;

public static class PanningHand
{
    [MTAThread]
    public static int Main()
    {
        return OneNoteSelection.SelectTool("#PanningHand");
    }
}
