using System;

public static class SelectAndType
{
    [MTAThread]
    public static int Main()
    {
        return OneNoteSelection.SelectTool("#SelectAndTypeMode");
    }
}
